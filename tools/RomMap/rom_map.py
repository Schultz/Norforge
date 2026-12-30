"""Which bytes of the ROM are the game's program, and where the ROM has the tables that sm's C holds as constants.
Writes src/Norforge.Game/Assets/ProgramMap.cs (addresses only, nothing of the ROM) and tools/Translate/tables.json.
Run from the repository's root:  python tools/RomMap/rom_map.py "<rom>"
Then tools/Translate/translate.py, which gives the tables their addresses."""
import base64, collections, glob, json, os, re, struct, sys

rom = open(sys.argv[1], 'rb').read()[-0x300000:]
GAME = 'src/Norforge.Game/Game/'
sources = {os.path.basename(f): open(f, encoding='utf-8').read() for f in glob.glob(GAME + '*.cs') + glob.glob(GAME + 'Banks/*.cs')}
off = lambda a: (a >> 16 & 0x7f) << 15 | a & 0x7fff
CODE_BANKS = {0x80, 0x81, 0x82, 0x84, 0x85, 0x86, 0x87, 0x88, 0x89, 0x8B, 0x8D, 0x8F, 0x90, 0x91, 0x92, 0x93, 0x94, 0x9B, 0xA0, 0xAD, 0xB4, *range(0xA2, 0xAB), 0xB2, 0xB3}

# ---- The program: from each function, along its instructions
def lengths():
    n = [0] * 256
    for hi in range(16):
        row = hi << 4
        odd = hi & 1
        n[row:row + 16] = [2, 2, 2, 2, 2, 2, 2, 2, 1, 3 if odd else 2, 1, 1, 3, 3, 3, 4]
        if odd: n[row + 4] = 2
    for op, size in {0x20: 3, 0x22: 4, 0x40: 1, 0x44: 3, 0x54: 3, 0x5C: 4, 0x60: 1, 0x62: 3, 0x6B: 1, 0x82: 3, 0xF4: 3}.items(): n[op] = size
    return n
SIZE = lengths()
BY_M = {0x09, 0x29, 0x49, 0x69, 0x89, 0xA9, 0xC9, 0xE9}
BY_X = {0xA0, 0xA2, 0xC0, 0xE0}
BRANCHES = {0x10, 0x30, 0x50, 0x70, 0x90, 0xB0, 0xD0, 0xF0}
# What reads its arguments after the call
INLINE = {0x8091A9: 8, 0x808024: 3, 0x80B0FF: 3, 0x888435: 4, 0x88846A: 4, 0x88847C: 4, 0x88849F: 5, 0x8884B9: 5, 0x8882C1: 4, 0x8483D7: 4, 0x82E039: 7}

program = {}        # address -> its size, for each instruction
inline = set()      # their bytes
ends = {}           # function -> flags when it is over: (m, x), None: not known (yet)
trouble = []

def function(start, m, x):
    """Its flags at the end."""
    if start in ends: return ends[start]
    ends[start] = None
    todo, seen, last = [(start, m, x, ())], set(), None
    while todo:
        a, m, x, stack = todo.pop()
        while True:
            if (a, stack) in seen: break
            if (a & 0xffff) < 0x8000:
                trouble.append((start, a, 'out of the ROM')); break
            seen.add((a, stack))
            o = off(a); op = rom[o]
            size = SIZE[op] + (op in BY_M and not m) + (op in BY_X and not x)
            bank, next_ = a & 0xff0000, a + size
            if op in (0x00, 0x02, 0x42, 0xDB):
                trouble.append((start, a, f'{op:02X}')); break
            if a in program and program[a] != size: trouble.append((start, a, 'two sizes'))
            program.setdefault(a, size)
            word = rom[o + 1] | rom[o + 2] << 8
            if op == 0xC2: m, x = m and not rom[o + 1] & 0x20, x and not rom[o + 1] & 0x10
            elif op == 0xE2: m, x = m or bool(rom[o + 1] & 0x20), x or bool(rom[o + 1] & 0x10)
            elif op == 0x08: stack += ((m, x),)
            elif op == 0x28 and stack: (m, x), stack = stack[-1], stack[:-1]
            elif op in BRANCHES: todo.append(((next_ + struct.unpack('b', rom[o + 1:o + 2])[0]) & 0xffff | bank, m, x, stack))
            elif op == 0x80: a = (next_ + struct.unpack('b', rom[o + 1:o + 2])[0]) & 0xffff | bank; continue
            elif op == 0x82: a = (next_ + word) & 0xffff | bank; continue
            elif op == 0x4C: a = bank | word; continue
            elif op == 0x5C: a = word | rom[o + 3] << 16; continue
            elif op in (0x20, 0x22):
                to = bank | word if op == 0x20 else word | rom[o + 3] << 16
                if to >> 16 >= 0x80 and to & 0x8000:
                    after = function(to, m, x)
                    if after: m, x = after
                    more = INLINE.get(to, 0)
                    inline.update(range(next_, next_ + more))
                    next_ += more
            elif op in (0x60, 0x6B, 0x40):
                if last is None: last = (m, x)
                break
            elif op in (0x6C, 0x7C, 0xDC): break
            a = next_
    ends[start] = last
    return last

sys.setrecursionlimit(100000)
starts = {int(a, 16) for text in sources.values() for a in re.findall(r'^    public static .*// 0x([0-9A-F]{6})$', text, re.M)}
fn = sources['Names.cs'][sources['Names.cs'].index('static class Fn'):]
starts |= {int(a, 16) for a in re.findall(r'const uint \w+ = 0x([0-9A-F]{6})', fn)}
starts = {a for a in starts if a >> 16 in CODE_BANKS and a & 0x8000}
for vector in (0xFFEA, 0xFFEE, 0xFFFC): function(0x800000 | struct.unpack_from('<H', rom, vector - 0x8000)[0], vector == 0xFFFC, vector == 0xFFFC)
for a in sorted(starts): function(a, False, False)

is_program = bytearray(0x300000)
for a, size in program.items():
    for i in range(size): is_program[off(a) + i] = 1
for a in inline: is_program[off(a)] = 1

# ---- What the C# reads by an address must be no program
read = {int(a, 16) for text in sources.values() for a in re.findall(r'RomPtr\(0x([0-9a-fA-F]{6})', text)}
wrong = sorted(a for a in read if a & 0x8000 and is_program[off(a)])
print(len(starts), 'functions;', sum(is_program), 'bytes of program;', len(trouble), 'troubles;', len(wrong), 'of', len(read), 'tables in it')
if '-v' in sys.argv:
    for t in trouble: print('%06X at %06X: %s' % t)
    print(' '.join(f'{a:06X}' for a in wrong))

# ---- The tables that the C# has with their values: where the ROM has the same bytes
WIDTH = {'byte': 1, 'sbyte': 1, 'ushort': 2, 'short': 2}
operands = collections.Counter()   # what the program names, in each bank
for a, size in program.items():
    if size == 3: operands[a & 0xff0000 | rom[off(a) + 1] | rom[off(a) + 2] << 8] += 1
    if size == 4: operands[rom[off(a) + 1] | rom[off(a) + 2] << 8 | rom[off(a) + 3] << 16] += 1
found, sizes, unsure, absent = collections.defaultdict(dict), {}, [], []
number = lambda v: int(v, 0)
def look(name, data, banks, says):
    places = []
    for bank in banks:
        start, end = off(bank << 16 | 0x8000), off(bank << 16 | 0x8000) + 0x8000
        at = rom.find(data, start, end)
        while at >= 0:
            places.append(bank << 16 | 0x8000 | at - start)
            at = rom.find(data, at + 1, end)
    if says in places: return says
    named = [a for a in places if operands[a] and not is_program[off(a)]]
    if len(named) == 1: return named[0]
    if len(places) == 1 and len(data) >= 6: return places[0]
    (unsure if places else absent).append((name, len(data), [f'{a:06X}' for a in places[:6]]))

for file, text in sources.items():
    if not file.startswith('Bank'): continue
    bank = int(file[4:6], 16)
    for m in re.finditer(r'readonly ConstTable<(\w+)> (\w+) = Table<\w+>\(\[(.*?)\]', text, re.S):
        kind, name, values = m[1], m[2], [number(v) for v in re.findall(r'-?\w+', m[3])]
        if kind not in WIDTH: continue
        w = WIDTH[kind]
        data = b''.join((v & (1 << 8 * w) - 1).to_bytes(w, 'little') for v in values)
        said = re.search(r'_([0-9A-F]{6})$', name)
        at = look(name, data, [bank], int(said[1], 16) if said else None)
        if at: found[f'{bank:02X}'][name] = f'{at:06X}'; sizes[at] = len(data)
    for m in re.finditer(r'readonly StartDmaCopy\* unk_(\w{6}) = Table<StartDmaCopy>\(\[new StartDmaCopy \{ chan = (\w+), dmap = (\w+), bbad = (\w+), a1 = new LongPtr \{ addr = (\w+), bank = (\w+) \}, das = (\w+) \}\]', text):
        chan, dmap, bbad, addr, its, das = [number(v) for v in m.groups()[1:]]
        data = bytes([chan, dmap, bbad]) + addr.to_bytes(2, 'little') + bytes([its]) + das.to_bytes(2, 'little')
        at = look('unk_' + m[1], data, [int(m[1][:2], 16)], int(m[1], 16))
        if at: found[f'{bank:02X}']['unk_' + m[1]] = f'{at:06X}'; sizes[at] = len(data)
print(sum(map(len, found.values())), 'tables found;', len(unsure), 'not sure;', len(absent), 'not there')
json.dump(found, open('tools/Translate/tables.json', 'w', encoding='utf-8', newline='\n'), indent=1)

# ---- What no patch changes for Norforge: the program, without the tables that are read
for at, size in sizes.items(): is_program[off(at):off(at) + size] = bytes(size)
for at in read:
    if at & 0x8000: is_program[off(at)] = 0
parts, at = [], 0
for m in re.finditer(b'\x01+', bytes(is_program)):
    parts += [m.start() - at, m.end() - m.start()]
    at = m.end()
packed = bytearray()
for n in parts:
    while n > 0x7f: packed.append(n & 0x7f | 0x80); n >>= 7
    packed.append(n)
text = base64.b64encode(packed).decode()
with open('src/Norforge.Game/Assets/ProgramMap.cs', 'w', encoding='utf-8', newline='\n') as o:
    o.write("""// Generated by tools/RomMap: places in the ROM, nothing of what is there.
namespace Norforge;

/// <summary>Which bytes of the ROM are the game's own program: Norforge has it in C#, and never reads them.</summary>
internal static class ProgramMap
{
    /// <summary>For each byte of the ROM.</summary>
    public static bool[] Read()
    {
        // How many bytes are not, how many are, and so on; 7 bits a byte, the low ones first, the high bit: more of them
        var map = new bool[RomFile.Size];
        int at = 0, n = 0, shift = 0;
        bool program = false;
        foreach (byte b in Convert.FromBase64String(Parts))
        {
            n |= (b & 0x7f) << shift;
            shift += 7;
            if ((b & 0x80) != 0)
                continue;
            if (program)
                map.AsSpan(at, n).Fill(true);
            at += n;
            program = !program;
            n = shift = 0;
        }
        return map;
    }

    private const string Parts = \"\"\"
""" + '\n'.join('        ' + text[i:i + 128] for i in range(0, len(text), 128)) + """
        \"\"\";
}
""")
print(len(parts) // 2, 'parts')
if '-v' in sys.argv:
    for t in unsure: print('?', *t)
    for t in absent: print('-', *t)
