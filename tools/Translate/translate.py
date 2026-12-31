"""Translates sm's C (external/sm, MIT) to C#: every function of the game under sm's name, one file per bank, in
src/Norforge.Game/Game/Banks. Needs pycparser. Run from the repository's root.

C's rules are made explicit where C#'s differ: conversions, conditions, falling through a switch's cases, gotos into
blocks (those blocks are taken apart), names declared again in an inner block."""
import bisect, copy, glob, json, os, re, sys
from pycparser import c_ast as A, c_parser

SM = 'external/sm/src/'
OUT = 'src/Norforge.Game/Game/Banks/'
HERE = os.path.dirname(os.path.abspath(__file__))
read = lambda f: open(SM + f, encoding='utf-8', errors='replace').read().replace('\r', '')
CONFIG = json.load(open(os.path.join(HERE, 'config.json')))
TABLES = json.load(open(os.path.join(HERE, 'tables.json')))

# ---------------------------------------------------------------- types
U8, S8, U16, S16, U32, S32 = [('i', s, g) for s in (1, 2, 4) for g in (False, True)]
U64, S64 = ('i', 8, False), ('i', 8, True)
BOOL, VOID, CMP = ('b',), ('v',), ('c',)   # CMP: a comparison: an int in C, a bool in C#
P = lambda t: ('p', t)
CS = {U8: 'byte', S8: 'sbyte', U16: 'ushort', S16: 'short', U32: 'uint', S32: 'int', U64: 'nuint', S64: 'nint', BOOL: 'bool', VOID: 'void', CMP: 'bool'}
BUILTIN = {'uint8': U8, 'int8': S8, 'uint16': U16, 'int16': S16, 'uint32': U32, 'int32': S32, 'uint': U32, 'uint8_t': U8, 'int8_t': S8,
           'uint16_t': U16, 'int16_t': S16, 'uint32_t': U32, 'int32_t': S32, 'uintptr_t': U64, 'size_t': U64, 'uint64': U64, 'int64': S64,
           'bool': BOOL, 'VoidP': U16, 'CoroutineRet': U8}
KEYWORDS = set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while'.split())
nm = lambda s: '@' + s if s in KEYWORDS else s

typedefs, structs, enums = dict(BUILTIN), {}, {}   # structs: name -> (size, align, [(field, type, offset)])
is_int = lambda t: t[0] == 'i'
def cs(t):
    if t in CS: return CS[t]
    if t[0] == 'p':
        if t[1][0] == 'f': return cs(t[1])
        return cs(t[1]) + '*'
    if t[0] == 's': return t[1]
    if t[0] == 'a': return cs(t[1]) + '*'
    if t[0] == 'f': return 'delegate*<' + ', '.join(cs(x) for x in [*t[2], t[1]]) + '>'
    raise Exception(t)
def size_align(t, pack=8):
    if t[0] == 'i': return t[1], t[1]
    if t[0] == 'b': return 1, 1
    if t[0] == 'p': return 8, 8
    if t[0] == 's': return structs[t[1]][:2]
    if t[0] == 'a':
        s, a = size_align(t[1]); return s * t[2], a
    raise Exception(t)
sizeof = lambda t: size_align(t)[0]

class Bad(Exception): pass

def const_eval(n):
    if isinstance(n, A.Constant): return parse_int(n.value)
    if isinstance(n, A.ID): return enums[n.name]
    if isinstance(n, A.UnaryOp) and n.op == '-': return -const_eval(n.expr)
    if isinstance(n, A.UnaryOp) and n.op == '~': return ~const_eval(n.expr)
    if isinstance(n, A.BinaryOp):
        a, b = const_eval(n.left), const_eval(n.right)
        return {'+': a + b, '-': a - b, '*': a * b, '|': a | b, '<<': a << b if 0 <= b < 64 else 0, '&': a & b, '/': a // b if b else 0}[n.op]
    raise Bad('not a constant')
def parse_int(s):
    if s[0] == "'": return ord(s[1:-1].encode().decode('unicode_escape'))
    return int(s.rstrip('uUlL'), 0)

def ctype(n, pack=8):
    if isinstance(n, A.TypeDecl): return ctype(n.type, pack)
    if isinstance(n, A.Typename): return ctype(n.type, pack)
    if isinstance(n, A.PtrDecl): return P(ctype(n.type, pack))
    if isinstance(n, A.ArrayDecl): return ('a', ctype(n.type, pack), const_eval(n.dim) if n.dim is not None else None)
    if isinstance(n, A.FuncDecl): return ('f', ctype(n.type, pack), tuple(params(n)[1]))
    if isinstance(n, A.IdentifierType):
        k = ' '.join(n.names)
        if k in typedefs: return typedefs[k]
        return {'void': VOID, 'int': S32, 'unsigned int': U32, 'char': S8, 'unsigned': U32, 'short': S16, 'long': S32, '_Bool': BOOL}[k]
    if isinstance(n, (A.Struct, A.Union)):
        name = n.name
        if n.decls is not None: layout(n, name, pack)
        return ('s', name)
    if isinstance(n, A.Enum):
        if n.values: add_enum(n)
        return S32
    raise Exception(type(n))
def params(f):
    names, types = [], []
    for p in (f.args.params if f.args else []):
        if isinstance(p, A.EllipsisParam): continue
        t = ctype(p.type)
        if t == VOID: continue
        if t[0] == 'a': t = P(t[1])
        if t[0] == 'f': t = P(t)
        names.append(getattr(p, 'name', None)); types.append(t)
    return names, types
def layout(n, name, pack):
    union, at, align, size, fields = isinstance(n, A.Union), 0, 1, 0, []
    for d in n.decls:
        inner = d.type
        anonymous = d.name is None
        if anonymous: ctype(inner, pack) if inner.name else layout(inner, '$' + str(id(inner)), pack)
        t = ('s', inner.name or '$' + str(id(inner))) if anonymous else ctype(inner, pack)
        s, a = size_align(t); a = min(a, pack)
        at = 0 if union else (at + a - 1) // a * a
        if anonymous: fields += [(f, ft, at + o) for f, ft, o in structs[t[1]][2]]
        else: fields.append((d.name, t, at))
        align = max(align, a); at += s; size = max(size, at)
    structs[name] = ((size + align - 1) // align * align, align, fields)
def add_enum(n):
    v = -1
    for e in n.values.enumerators:
        v = const_eval(e.value) if e.value is not None else v + 1
        enums[e.name] = v

# ---------------------------------------------------------------- reading the C
def strip(s):
    s = re.sub(r'/\*.*?\*/', lambda m: '\n' * m[0].count('\n'), s, flags=re.S)
    return re.sub(r'//[^\n]*', '', s)
COROUTINE = [
    (r'COROUTINE_BEGIN\((\w+), (\d+)\);?', r'@BEGIN \1@ switch(*_state_variable_) { case \2: ;'),
    (r'COROUTINE_MANUAL_POS\((\d+)\);?', r'case (\1): ;'),
    (r'(?m)COROUTINE_AWAIT_ONLY\((.*)\);?[ \t]*$', r'if (\1) return 1;'),
    (r'COROUTINE_AWAIT\((\d+), (.*)\);', r'case (\1): if (\2) { *_state_variable_ = (\1); return 1; }'),
    (r'COROUTINE_END\((\d+)\)', r'} *_state_variable_ = (\1); return 0'),
    (r'LONGPTR\((\w+)\)', lambda m: '{%s, %s}' % (hex(int(m[1], 0) & 0xffff), hex(int(m[1], 0) >> 16))),
    (r'CHECK_locret_868728\((.*?)\)', r'(unk_868729[\1] & 0x80 ? -1 : 0)'),
    (r'CHECK_locret_A0C434\((.*?)\)', r'(byte_A0C435[\1] & 0x80 ? -1 : 0)'),
    (r'TILEMAP_ADDR\((.*?)\)', r'(&g_ram[0x2000 + \1])'),
    (r'__fastcall|FORCEINLINE|NORETURN', ''),
]
places = {}
variables, romtables, fns, headers = {}, {}, {}, ''   # variables: name -> (is reference, type)
def directives(s, f):
    out = []
    s = re.sub(r'\\\n', ' ', s)
    for line in s.split('\n'):
        m = re.match(r'\s*#\s*define\s+(\w+)(\(?)(.*)', line)
        if m and not (m[2] and re.match(r'[\w, ]*\)', m[3]) and not m[3].startswith('(')) :
            name, body = m[1], (m[2] + m[3]).strip()
            v = re.fullmatch(r'\((\*?)\(?\(?(\w+)\s*\*\)\s*\((g_s?ram)\s*\+\s*(0x[0-9A-Fa-f]+)\)\)', body)
            r = re.fullmatch(r'\((\*?)\(?(\w+) ?\*\)RomFixedPtr\((0x[0-9a-fA-F]+)\)\)', body.replace('((', '(', 1) if body.startswith('((') else body)
            if name.startswith('fn') and re.fullmatch(r'0x[0-9A-Fa-f]+', body): fns.setdefault(name[2:], int(body, 16))
            elif v: variables.setdefault(name, (bool(v[1]), v[2])); places.setdefault(name, int(v[4], 16) if v[3] == 'g_ram' else None)
            elif r:
                if name in romtables and romtables[name][:2] != (r[2], int(r[3], 16)): print('  two tables called', name, romtables[name], r[2], r[3], f)
                romtables[name] = (r[2], int(r[3], 16), f, bool(r[1]))
        out.append('' if line.lstrip().startswith('#') else line)
    s = '\n'.join(out)
    for a, b in COROUTINE: s = re.sub(a, b, s)
    if '@BEGIN' in s:
        head, *rest = s.split('@BEGIN ')
        s = head + ''.join(x[x.index('@') + 1:].replace('*_state_variable_', x[:x.index('@')]) for x in rest)
    return s
def header(f, text=None):
    s = directives(strip(text if text is not None else read(f)), None)
    s = re.sub(r'extern uint8 g_ram.*', '', s)
    return s

parser = c_parser.CParser()
PRE = 'typedef unsigned char uint8; typedef signed char int8; typedef unsigned short uint16; typedef short int16; typedef unsigned int uint32; typedef int int32; typedef unsigned int uint; typedef unsigned char uint8_t; typedef signed char int8_t; typedef unsigned short uint16_t; typedef short int16_t; typedef unsigned int uint32_t; typedef int int32_t; typedef unsigned long long uintptr_t; typedef unsigned long long size_t; typedef _Bool bool; typedef unsigned long long uint64; typedef long long int64; typedef unsigned short VoidP; typedef unsigned char CoroutineRet;\n'
TYPES_H = '''typedef struct LongPtr { VoidP addr; uint8 bank; } LongPtr;
typedef struct PairU16 { uint16 k, j; } PairU16; typedef struct Point16U { uint16 x, y; } Point16U; typedef struct Rect16U { uint16 x, y, w, h; } Rect16U;
typedef struct SpcPlayer SpcPlayer; typedef struct Snes Snes;
static inline uint16 abs16(uint16 t) { return sign16(t) ? -t : t; } static inline uint8 abs8(uint8 t) { return sign8(t) ? -t : t; }
static inline int IntMin(int a, int b) { return a < b ? a : b; } static inline int IntMax(int a, int b) { return a > b ? a : b; }
static inline uint UintMin(uint a, uint b) { return a < b ? a : b; } static inline uint UintMax(uint a, uint b) { return a > b ? a : b; }
static inline uint16 swap16(uint16 v) { return (v << 8) | (v >> 8); }
static inline bool __CFADD__uint16(uint16 x, uint16 y) { return (uint16)(x) > (uint16)(x + y); }
static inline bool __CFADD__uint8(uint8 x, uint8 y) { return (uint8)(x) > (uint8)(x + y); }
static inline void SetHiLo(uint16 *hi, uint16 *lo, uint32 t) { *lo = t; *hi = t >> 16; }
static inline void AddToHiLo(uint16 *hi, uint16 *lo, uint32 v) { uint32 t = *lo + (*hi << 16) + v; *lo = t; *hi = t >> 16; }
'''
rtl = read('sm_rtl.h'); rtl = rtl[:rtl.index('#if defined(_DEBUG)')] + rtl[rtl.index('#endif', rtl.index('#if defined(_DEBUG)')):]
rtl = re.sub(r'static inline .*?RomPtr.*\n', '', rtl)
directives(strip(read('variables_extra.h')), None)
HEAD1 = PRE + TYPES_H + header('sm_rtl.h', rtl) + header('ida_types.h')
HEAD2 = header('variables.h', re.sub(r'static inline void (AddToHiLo|SetHiLo).*?\n}\n', '', read('variables.h'), flags=re.S)) + header('enemy_types.h') + header('funcs.h')
# The sound: what plays the music and sounds (spc_player.c), and the chip (dsp.c), a class of their own
def sound(f):
    t = read(f)
    t = re.sub(r'#if (!?)MY_CHANGES\n(.*?)#endif\n', lambda m: '' if m[1] else m[2], t, flags=re.S)
    t = re.sub(r'typedef struct (MemMap|MemMapSized) \{.*?\} \1;|static const (MemMap|MemMapSized) \w+\[\] = \{.*?\n\};', '', t, flags=re.S)
    t = re.sub(r'  DspRegWriteHistory \*hist = .*?\n  \}\n', '', t, flags=re.S)   # Dsp_Write's log, for sm's own tests
    t = re.sub(r'void dsp_saveload\(.*?\n\}\n|void SpcPlayer_CopyVariables\w+\(SpcPlayer \*p\) \{.*?\n\}\n', '', t, flags=re.S)   # for sm's snapshots
    return re.sub(r'typedef struct (Apu|Dsp|SpcPlayer|Snes) \1;', '', t[:t.index('// =======')] if '// =======' in t else t)
SOUND = ['snes/dsp.c', 'spc_player.c']
HEAD2 += 'typedef struct Dsp Dsp; ' + header('dsp', re.sub(r'.*SaveLoadFunc.*', '', sound('snes/dsp.h'))) + header('regs', read('snes/dsp_regs.h')) + header('spc', sound('spc_player.h'))
# declarations already in funcs.h of spc_player and tracing are not needed
sources = [f for f in sorted(os.listdir(SM)) if re.fullmatch(r'sm_[89ab]\w\.c', f)] + SOUND

# ---------------------------------------------------------------- expressions
class E:
    def __init__(s, code, t, prec=15, const=None, lv=None, addr=None, named=False, truth=None, size=None):
        s.code, s.t, s.prec, s.const, s.lv, s.addr, s.named, s.truth, s.size = code, t, prec, const, lv, addr, named, truth, size
par = lambda e, p: e.code if e.prec >= p else '(' + e.code + ')'
def lit(v, t=S32):
    code = (hex(v) if v > 0xfff else str(v)) if v >= 0 else '-' + (hex(-v) if -v > 0xfff else str(-v))
    if v > 0x7fffffff: code += 'u'
    return E(code, t, 14 if v < 0 else 15, const=v)
def wrap(v, t):
    if t == BOOL: return int(v != 0)
    b = t[1] * 8; v &= (1 << b) - 1
    return v - (1 << b) if t[2] and v >> (b - 1) else v
def as_int(e):
    if e.t in (CMP, BOOL): return E(par(e, 4) + ' ? 1 : 0', S32, 3)
    return e
def cond(e):
    if e.truth: return e.truth
    if e.t in (CMP, BOOL): return E(e.code, CMP, e.prec)
    if e.const is not None and not e.named: return E('true' if e.const else 'false', CMP)
    if e.t[0] in 'pa': return E(par(e, 10) + ' != null', CMP, 9)
    return E(par(e, 10) + ' != 0', CMP, 9)
def implicit(a, b):
    if a == b: return True
    if a == BOOL or b == BOOL: return False
    if b[2] == a[2]: return a[1] <= b[1]
    return b[2] and not a[2] and a[1] < b[1]
def conv(e, t, explicit=False):
    if t == VOID: return e
    if t == BOOL: c = cond(e); return E(c.code, BOOL, c.prec)
    if t[0] == 'i':
        if e.t[0] in 'pa':
            return E(f'({cs(t)}){"(" + e.code + ")" if e.code[0] in "*&" and t[1] == 8 else par(e, 14)}', t, 14)
        e = as_int(e)
        if e.t[0] != 'i': raise Bad(f'{e.t} to {t}: {e.code}')
        if e.const is not None:
            v = wrap(e.const, t)
            if e.named and v == e.const: return E(e.code, t, e.prec, const=v, named=True)
            r = E(e.code, t, e.prec, const=v) if v == e.const and not (t == U32 and v > 0x7fffffff) else lit(v, t)
            return r
        if t[1] == 8 and e.code[0] in '*&-+~': return E(f'({cs(t)})({e.code})', t, 14)
        if implicit(e.t, t): return E(e.code, t, e.prec, lv=None)if not explicit or e.t == t else E(f'({cs(t)}){par(e, 14)}', t, 14)
        return E(f'({cs(t)}){par(e, 14)}', t, 14)
    if t[0] == 'p':
        if e.const == 0: return E('null', t)
        if e.t[0] == 'a': e = E(e.code, P(e.t[1]), e.prec)
        if e.t == t or t == P(VOID) and not explicit: return E(e.code, t, e.prec)
        return E(f'({cs(t)}){par(e, 14)}', t, 14)
    if t[0] == 's':
        if e.t != t: raise Bad(f'{e.t} to {t}')
        return e
    raise Bad(str(t))
PREC = {'*': 13, '/': 13, '%': 13, '+': 12, '-': 12, '<<': 11, '>>': 11, '<': 10, '>': 10, '<=': 10, '>=': 10, '==': 9, '!=': 9, '&': 8, '^': 7, '|': 6, '&&': 5, '||': 4}
def common(a, b):
    if U64 in (a, b) or S64 in (a, b): return U64
    return U32 if U32 in (a, b) else S32
def binary(op, a, b):
    p = PREC[op]
    if op in ('&&', '||'):
        a, b = cond(a), cond(b)
        return E(f'{par(a, p)} {op} {par(b, p + 1)}', CMP, p)
    pa, pb = a.t[0] in 'pa', b.t[0] in 'pa'
    if pa or pb:
        if op in '+-' and pa and pb:
            return E(f'(int)({par(a, 12)} - {par(b, 13)})', S32, 14)
        if op in ('+', '-'):
            if pb: a, b = b, a
            b = as_int(b); t = a.t if a.t[0] == 'p' else P(a.t[1])
            if b.const is not None and b.const < 0 and not b.named: op, b = '-' if op == '+' else '+', lit(-b.const)
            return E(f'{par(a, 12)} {op} {par(b, 13)}', t, 12)
        if not pa: a = conv(a, b.t)
        elif not pb: b = conv(b, a.t)
        elif a.t != b.t and VOID not in (a.t[1], b.t[1]): b = conv(b, a.t)
        return E(f'{par(a, p)} {op} {par(b, p + 1)}', CMP, p)
    a, b = as_int(a), as_int(b)
    if not (is_int(a.t) and is_int(b.t)): raise Bad(f'{a.t} {op} {b.t}')
    if op in ('<<', '>>'):
        t = common(a.t, S32)
        if a.const is not None and b.const is not None: return lit(wrap(a.const << b.const if op == '<<' else a.const >> b.const, t), t)
        if b.t == U32: b = conv(b, S32)
        return E(f'{par(a, p)} {op} {par(b, p + 1)}', t, p)
    t = common(a.t, b.t)
    if p in (9, 10):
        if t != S32: a, b = conv(a, t), conv(b, t)
        return E(f'{par(a, p)} {op} {par(b, p + 1)}', CMP, p)
    if a.const is not None and b.const is not None and not (a.named or b.named):
        x, y = a.const, b.const
        v = {'+': x + y, '-': x - y, '*': x * y, '&': x & y, '|': x | y, '^': x ^ y, '/': int(x / y) if y else 0, '%': x % y if y else 0}[op]
        return lit(wrap(v, t), t)
    if op in ('+', '-') and b.const is not None and b.const < 0 and not b.named: op, b = '-' if op == '+' else '+', lit(-b.const, t)
    if t != S32: a, b = conv(a, t), conv(b, t)
    c = None
    if a.const is not None and b.const is not None:
        x, y = a.const, b.const; c = wrap({'+': x + y, '-': x - y, '*': x * y, '&': x & y, '|': x | y, '^': x ^ y}.get(op, 0), t)
    return E(f'{par(a, p)} {op} {par(b, p + 1)}', t, p, const=c, named=c is not None)

funcs, globals_, statics = {}, {}, {}   # name -> type
SIGS = {}
def sig(text):
    m = re.match(r'(\S+) (\w+)\((.*)\)', text); g = lambda s: {'u8': U8, 'u16': U16, 'u32': U32, 'int': S32, 'uint': U32, 'u8*': P(U8), 'u16*': P(U16), 'void*': P(VOID), 'void': VOID, 'bool': BOOL, 'LongPtr*': P(('s', 'LongPtr'))}[s]
    SIGS[m[2]] = (g(m[1]), [g(x.strip()) for x in m[3].split(',') if x.strip()])
for s in CONFIG['runtime']: sig(s)

class Fun:
    """One function on its way to C#."""
    def __init__(s, unit, name, node):
        s.unit, s.name, s.node, s.scopes, s.lines, s.hoisted = unit, name, node, [], [], []
        s.hoist = name in CONFIG['hoist'] or name is not None and name.endswith('_Async'); s.uses, s.fields, s.values = set(), set(), set()   # for the random checks: what it reads and compares with
        s.top = {}; s.zero = name in CONFIG['zero']

    def lookup(s, n):
        for sc in reversed(s.scopes):
            if n in sc: return sc[n]

    # ---- expressions
    def ex(s, n):
        return getattr(s, 'x_' + type(n).__name__)(n)
    def x_Constant(s, n):
        if n.type == 'string': return E(f'Text({n.value})', P(U8))
        v = parse_int(n.value); s.values.add(v & 0xffffffff); code = n.value.rstrip('uUlL')
        if n.value[0] == "'": return lit(v)
        if code[0] == '0' and code.isdigit() and len(code) > 1: return lit(v)
        u = v > 0x7fffffff or 'u' in n.value.lower()
        return E(code + ('u' if v > 0x7fffffff else ''), U32 if u else S32, const=v)
    def x_ID(s, n):
        k = n.name
        v = s.lookup(k)
        if v: return v
        if k in ('g_ram', 'g_sram', 'g_rom'): return E(k, P(U8))
        if k in ('true', 'false'): return E(k, CMP)
        if k == 'NULL': return E('null', P(VOID), const=0)
        if k in s.unit.statics: return s.unit.statics[k]
        if k in globals_: return globals_[k]
        if k in enums: s.values.add(enums[k] & 0xffffffff)
        if k in enums: return E(k, S32, const=enums[k], named=True)
        if k in variables:
            ref, t = variables[k]; t = typedefs[t]
            if places.get(k) is not None: s.uses.add((places[k], sizeof(t) if ref and is_int(t) else -sizeof(t) if is_int(t) else 0))
            return E(k, t, lv='ref') if ref else E(k, P(t))
        if k in romtables:
            t = typedefs[romtables[k][0]]
            return E(s.unit.romname(k), t, lv='ref') if romtables[k][3] else E(s.unit.romname(k), P(t))
        if k == 'kCoroutineNone': return lit(0)
        if k.startswith('fn') and k[2:] in fns: s.values.add(fns[k[2:]])
        if k.startswith('fn') and k[2:] in fns: return E('Fn.' + k[2:], U32, const=fns[k[2:]], named=True)
        if k in funcs or k in s.unit.funcs:
            f = s.unit.funcs.get(k) or funcs[k]
            return E('&' + s.unit.fname(k), P(('f', f[0], tuple(f[1]))), 14)
        raise Bad('unknown name ' + k)
    def x_Cast(s, n):
        t = ctype(n.to_type)
        e = s.ex(n.expr)
        if t == VOID: return e
        if t[0] == 'p' and isinstance(n.expr, A.UnaryOp) and n.expr.op == '&' and e.t == t: return e
        r = conv(e, t, True)
        return E(r.code, t, r.prec, const=r.const, named=r.named)
    def addr(s, e):
        if e.addr: return E(e.addr, P(e.t))
        if e.size: return E(e.code, e.t if e.t[0] == 'p' else P(e.t[1]), e.prec)
        if e.t[0] == 'a': return E(e.code, P(e.t[1]), e.prec)
        if e.lv == 'fixed': return E('&' + par(e, 14), P(e.t), 14)
        if e.lv == 'ref': return E(f'Ptr(ref {e.code})', P(e.t))
        raise Bad('address of ' + e.code)
    def x_UnaryOp(s, n):
        op = n.op
        if op == 'sizeof':
            t = ctype(n.expr) if isinstance(n.expr, A.Typename) else None
            if t is None:
                e = s.ex(n.expr); t = e.t
                if e.size: return lit(e.size)
            return lit(sizeof(t))
        e = s.ex(n.expr)
        if op == '&':
            if e.t[0] == 'p' and e.t[1][0] == 'f' and e.code[0] == '&': return e
            if e.size and not e.lv: return E(e.code, e.t, e.prec)
            return s.addr(e)
        if op == '*':
            if e.t[0] not in 'pa': raise Bad('* of ' + e.code)
            if e.t[1][0] == 'f': return e
            if e.code.startswith('&') and e.prec == 14 and re.fullmatch(r'&\w+', e.code): return E(e.code[1:], e.t[1], lv='fixed')
            return E('*' + par(e, 14), e.t[1], 14, lv='fixed', addr=e.code if e.prec == 15 else '(' + e.code + ')')
        if op in ('++', '--', 'p++', 'p--'):
            if op[0] == 'p': return E(par(e, 15) + op[1:], e.t, 15)
            return E(op + par(e, 14), e.t, 14)
        if op == '!':
            if e.t in (CMP, BOOL) or e.truth:
                c = cond(e)
                m = re.fullmatch(r'(.*) (!=|==) (0|null)', c.code) if c.prec == 9 else None
                if m and '==' not in m[1] and '!=' not in m[1]: return E(f'{m[1]} {"==" if m[2] == "!=" else "!="} {m[3]}', CMP, 9)
                return E('!' + par(c, 14), CMP, 14)
            if e.t[0] in 'pa': return E(par(e, 10) + ' == null', CMP, 9)
            return E(par(e, 10) + ' == 0', CMP, 9)
        e = as_int(e)
        t = common(e.t, S32)
        if e.const is not None and not e.named: return lit(wrap(-e.const if op == '-' else ~e.const if op == '~' else e.const, t), t)
        if op == '+': return E(e.code, t, e.prec)
        if op == '-' and t == U32: return E('0 - ' + par(conv(e, U32), 13), U32, 12)
        c = None if e.const is None else wrap(-e.const if op == '-' else ~e.const, t)
        return E(op + par(e, 15 if e.code[:1] == op else 14), t, 14, const=c, named=c is not None)
    def x_BinaryOp(s, n): return binary(n.op, s.ex(n.left), s.ex(n.right))
    def x_TernaryOp(s, n):
        c, a, b = cond(s.ex(n.cond)), s.ex(n.iftrue), s.ex(n.iffalse)
        if a.t in (CMP, BOOL) and b.t in (CMP, BOOL): t = CMP
        elif a.t[0] in 'pa' or b.t[0] in 'pa':
            t = a.t if a.t[0] in 'pa' and a.const != 0 else b.t
            a, b = conv(a, t), conv(b, t)
        elif a.t[0] == 's': t = a.t
        else:
            a, b = as_int(a), as_int(b)
            t = a.t if a.t == b.t else common(a.t, b.t)
            if t == U32: a, b = conv(a, t), conv(b, t)
        return E(f'{par(c, 4)} ? {par(a, 3)} : {par(b, 3)}', t, 3)
    def x_ArrayRef(s, n):
        a, i = s.ex(n.name), as_int(s.ex(n.subscript))
        if a.t[0] not in 'pa': raise Bad('index of ' + a.code)
        t = a.t[1]
        if t[0] == 'a': return E(f'({par(a, 12)} + {par(i, 13)} * {t[2]})', t, 15)
        return E(f'{par(a, 15)}[{i.code}]', t, lv='fixed' if not a.t[1][0] == 'p' else 'fixed')
    def x_StructRef(s, n):
        a = s.ex(n.name); f = n.field.name
        if n.type == '->': st = a.t[1]; code = f'{par(a, 15)}->{nm(f)}'; lv = 'fixed'
        elif a.addr: st = a.t; code = f'{a.addr}->{nm(f)}'; lv = 'fixed'
        else: st = a.t; code = f'{par(a, 15)}.{nm(f)}'; lv = a.lv
        for g, t, o in structs[st[1]][2]:
            if g == f:
                if st[1].startswith('Enemy') and is_int(t): s.fields.add(o)
                if t[0] == 'a': return E(code, P(t[1]) if t[1][0] != 'a' else t, size=sizeof(t))
                return E(code, t, lv=lv)
        raise Bad(f'no field {f} in {st[1]}')
    def x_Assignment(s, n):
        l, r = s.ex(n.lvalue), s.ex(n.rvalue)
        t = l.t
        if n.op == '=':
            return E(f'{l.code} = {conv(r, t).code}', t, 2)
        op = n.op[:-1]
        if t[0] == 'p': return E(f'{l.code} {n.op} {par(as_int(r), 3)}', t, 2)
        r = as_int(r)
        if t == BOOL: return E(f'{l.code} {n.op} {cond(r).code}', t, 2)
        if op in ('<<', '>>'): return E(f'{l.code} {n.op} {conv(r, S32).code if r.t == U32 else r.code}', t, 2)
        if op in '+-' and r.const is not None and r.const < 0 and not r.named: op, r = '-' if op == '+' else '+', lit(-r.const)
        if op in '/%' and not (implicit(r.t, t) or r.const is not None):
            return E(f'{l.code} = {conv(binary(op, l, r), t).code}', t, 2)
        return E(f'{l.code} {op}= {conv(r, t).code}', t, 2)
    def x_ExprList(s, n):
        parts = [s.ex(x) for x in n.exprs]; last = parts[-1]
        for p in parts:
            if p.t == VOID:
                m = re.fullmatch(r'(.*?)\((.*)\)', p.code) if p.code[-3:] != ']()' else re.fullmatch(r'(.*)\((.*)\)', p.code)
                p.code = f'Do({"" if m[1][-1] == "]" else "&"}{m[1]}{", " + m[2] if m[2] else ""})'
        c = cond(last) if last.truth or last.t in (CMP, BOOL) else last
        for p in reversed(parts[:-1]): c = E(f'After({"(nint)(" + p.code + ")" if p.t[0] == "p" else p.code}, {c.code})', c.t)
        return c
    def x_CompoundLiteral(s, n): return s.unit.init(s, ctype(n.type), n.init)
    def x_InitList(s, n): raise Bad('initializer')
    def x_FuncCall(s, n):
        args = n.args.exprs if n.args else []
        if isinstance(n.name, A.ID):
            k = n.name.name
            m = getattr(s, 'm_' + k.strip('_'), None)
            if m and not s.lookup(k): return m(*args)
            r = re.fullmatch(r'RomPtr_([89AB][0-9A-F])', k)
            if r: return E(f'RomPtr(0x{r[1]}, {conv(s.ex(args[0]), U16).code})', P(U8))
            f = SIGS.get(k) or s.unit.funcs.get(k) or funcs.get(k)
            if f and not s.lookup(k):
                s.unit.calls.setdefault(s.name, set()).add(k)
                if len(f[1]) != len(args): raise Bad(f'{k}: {len(args)} arguments, not {len(f[1])}')
                return E(f'{s.unit.fname(k)}({", ".join(conv(s.ex(a), t).code for a, t in zip(args, f[1]))})', f[0])
        e = s.ex(n.name)
        if e.t[0] != 'p' or e.t[1][0] != 'f': raise Bad('call of ' + e.code)
        f = e.t[1]
        return E(f'{par(e, 15)}({", ".join(conv(s.ex(a), t).code for a, t in zip(args, f[2]))})', f[1])
    # macros
    def sign(s, a, bits):
        e = as_int(s.ex(a)); e = conv(e, S32) if e.t == U32 and bits < 32 else e
        c = binary('&', e, lit(1 << bits - 1))
        return E(c.code, c.t, c.prec, truth=E(f'Sign{bits}({e.code})', CMP))
    def m_sign8(s, a): return s.sign(a, 8)
    def m_sign16(s, a): return s.sign(a, 16)
    def m_sign32(s, a): return cond_int(binary('<', conv(s.ex(a), S32), lit(0)))
    def part(s, a, t, high):
        e = s.ex(a)
        if e.t[0] != 'i' and not e.lv: raise Bad('part of ' + e.code)
        size = sizeof(e.t); n = t[1]
        if high and e.t == U16 and t == U8: f = 'Hi'
        elif not high and e.t == U16 and t == U8: f = 'Lo'
        else: f = None
        at = size // n - 1 if high else 0
        if e.lv and f: code, lv = f'{f}(ref {e.code})', 'ref'
        elif e.lv:
            p = s.addr(e); code, lv = f'(({cs(t)}*){par(p, 14)})[{at}]', 'fixed'
        else: code, lv = None, None
        # read only: a cast or a shift; what is assigned to uses the reference
        read_ = conv(e, t, True) if not high else conv(binary('>>', conv(e, {1: U8, 2: U16, 4: U32}[size], True), lit((size - n) * 8)), t, True)
        r = E(read_.code, t, read_.prec); r.write = (code, lv)
        return r
    def m_LOBYTE(s, a): return s.part(a, U8, False)
    def m_HIBYTE(s, a): return s.part(a, U8, True)
    def m_LOWORD(s, a): return s.part(a, U16, False)
    def m_HIWORD(s, a): return s.part(a, U16, True)
    def reinterpret(s, a, t):
        e = s.ex(a); p = conv(s.addr(e), P(t), True)
        return E('*' + par(p, 14), t, 14, lv='fixed', addr='(' + p.code + ')')
    def m_BYTE(s, a): return s.reinterpret(a, U8)
    def m_WORD(s, a): return s.reinterpret(a, U16)
    def m_DWORD(s, a): return s.reinterpret(a, U32)
    def deref(s, a, t):
        e = s.ex(a)
        if t == U16 and e.t == P(U8):
            r = E(f'Word({e.code})', U16); r.write = ('*(ushort*)' + par(e, 14), 'fixed'); return r
        p = conv(e, P(t), True)
        return E('*' + par(p, 14), t, 14, lv='fixed', addr='(' + p.code + ')')
    def m_GET_WORD(s, a): return s.deref(a, U16)
    def m_GET_BYTE(s, a): return s.deref(a, U8)
    def m_load24(s, a):
        return binary('&', s.reinterpret(a, U32), lit(0xffffff))
    def m_GET_HIBYTE(s, a): return binary('>>', binary('&', s.ex(a), lit(0xff00)), lit(8))
    def m_PAIR32(s, a, b): return binary('|', binary('<<', conv(s.ex(a), U32, True), lit(16)), conv(s.ex(b), U16, True))
    def m_IPAIR32(s, a, b): return binary('|', binary('<<', s.ex(a), lit(16)), conv(s.ex(b), U16, True))
    def m_PAIR16(s, a, b): return binary('|', conv(binary('<<', s.ex(a), lit(8)), U16, True), conv(s.ex(b), U8, True))
    def m_INT16_SHL8(s, a): return binary('<<', conv(s.ex(a), S16, True), lit(8))
    def m_INT16_SHL16(s, a): return binary('<<', conv(s.ex(a), S16, True), lit(16))
    def m_XY(s, a, b): return binary('+', binary('*', s.ex(b), lit(64)), s.ex(a))
    def m_FUNC16(s, a):
        if a.name not in fns: raise Bad('no address of ' + a.name)
        s.values.add(fns[a.name] & 0xffff)
        return E(f'Low(Fn.{a.name})', U16)
    def m_ADDR16_OF_RAM(s, a):
        e = s.ex(a)
        return E(f'Addr16({s.addr(e).code})', U16)
    def m_countof(s, a): e = s.ex(a); return lit(e.size // sizeof(e.t[1]))
    m_arraysize = m_countof
    def m_RomFixedPtr(s, a): return E(f'RomPtr({conv(s.ex(a), U32).code})', P(U8))
    def m_INSTR_RETURN_ADDR(s, a): return E(f'(ushort*)(nuint)({as_int(s.ex(a)).code})', P(U16), 14)
    def m_INSTRB_RETURN_ADDR(s, a): return E(f'(byte*)(nuint)({as_int(s.ex(a)).code})', P(U8), 14)
    def m_INSTR_INCR_BYTES(s, a, b): return E(f'(ushort*)((byte*){par(s.ex(a), 14)} + {par(as_int(s.ex(b)), 13)})', P(U16), 14)
    def m_INSTR_ADDR_TO_PTR(s, k, j): return E(f'(int)((byte*){par(s.ex(j), 14)} - RomBankBase(gEnemyData({conv(s.ex(k), S32).code})->bank))', S32, 14)
    def m_offsetof(s, t, f):
        st = ctype(t)[1]; f = f.name
        return lit(next(o for g, _, o in structs[st][2] if g == f))
    def m_memcpy(s, d, x, n): return E(f'Copy({s.ex(d).code}, {s.ex(x).code}, {conv(s.ex(n), S32).code})', VOID)
    m_memmove = m_MemCpy = m_memcpy
    def m_memset(s, d, v, n): return E(f'Fill({s.ex(d).code}, {conv(s.ex(v), U8).code}, {conv(s.ex(n), S32).code})', VOID)
    def m_strcpy(s, d, x): return E(f'*(ushort*){par(s.ex(d), 14)} = {ord(eval(x.value))}', U16, 2)
    def m_Die(s, a): return E(f'throw new InvalidOperationException({a.value})', VOID)
    def m_memcmp(s, a, b, n): return E(f'Compare({s.ex(a).code}, {s.ex(b).code}, {s.ex(n).code})', S32)
    def m_Warning(s, a): return E('', VOID)
    def m_assert(s, a): return E('', VOID)
    def m_printf(s, *a): return E('', VOID)

    # ---- statements
    def emit(s, line, d): s.lines.append('    ' * d + line if line else '')
    def st(s, n, d):
        getattr(s, 's_' + type(n).__name__, s.s_expr)(n, d)
    def s_NoneType(s, n, d): pass
    def s_expr(s, n, d):
        e = s.ex(n)
        if not e.code: return
        ok = isinstance(n, (A.Assignment,)) or isinstance(n, A.FuncCall) and re.search(r'\)$', e.code) and e.code[0] not in '(*' or isinstance(n, A.UnaryOp) and n.op in ('++', '--', 'p++', 'p--')
        s.emit((e.code if ok or e.code.startswith(('throw', '*(ushort*)')) and ' = ' in e.code + ' = ' else '_ = ' + e.code) + ';', d)
    def s_ExprList(s, n, d):
        for x in n.exprs: s.st(x, d)
    def s_EmptyStatement(s, n, d): pass
    def body(s, items, d):
        for i, x in enumerate(items):
            s.st(x, d)
    def s_Compound(s, n, d):
        s.emit('{', d); s.scopes.append({}); s.body(n.block_items or [], d + 1); s.scopes.pop(); s.emit('}', d)
    def sub(s, n, d, brace=False):
        """What an if or a loop controls."""
        while isinstance(n, A.Compound) and len(n.block_items or []) == 1 and not isinstance(n.block_items[0], (A.Decl, A.Label, A.DeclList)): n = n.block_items[0]
        if isinstance(n, A.Label): n = A.Compound([n])
        if isinstance(n, A.ExprList): n = A.Compound(list(n.exprs))
        start = len(s.lines)
        if isinstance(n, A.Compound): s.s_Compound(n, d); return
        s.st(n, d + 1)
        got = s.lines[start:]
        if not got: s.emit('{ }', d)
        elif brace and isinstance(n, (A.If, A.For, A.While)):
            s.lines[start:] = ['    ' * d + '{'] + got + ['    ' * d + '}']
    def s_If(s, n, d, lead=''):
        s.emit(f'{lead}if ({cond(s.ex(n.cond)).code})', d)
        s.sub(n.iftrue if n.iftrue is not None else A.EmptyStatement(), d, brace=n.iffalse is not None)
        if n.iffalse is not None:
            f = n.iffalse
            while isinstance(f, A.Compound) and len(f.block_items or []) == 1 and isinstance(f.block_items[0], A.If): f = f.block_items[0]
            if isinstance(f, A.If): s.s_If(f, d, 'else ')
            else: s.emit('else', d); s.sub(f, d)
    def s_While(s, n, d): s.emit(f'while ({cond(s.ex(n.cond)).code})', d); s.sub(n.stmt, d)
    def s_DoWhile(s, n, d):
        s.emit('do', d); s.sub(n.stmt, d); s.emit(f'while ({cond(s.ex(n.cond)).code});', d)
    def s_For(s, n, d):
        s.scopes.append({})
        init = ''
        if isinstance(n.init, A.DeclList):
            t = None; parts = []
            for x in n.init.decls:
                t, name, i = s.decl(x)
                if s.hoist: name = s.hoist_as(x.name, name, t)
                parts.append(name + ' = ' + i)
            init = ('' if s.hoist else cs(t) + ' ') + ', '.join(parts)
        elif n.init is not None: init = ', '.join(s.ex(x).code for x in (n.init.exprs if isinstance(n.init, A.ExprList) else [n.init]))
        c = cond(s.ex(n.cond)).code if n.cond is not None else ''
        nx = ', '.join(s.ex(x).code for x in (n.next.exprs if isinstance(n.next, A.ExprList) else [n.next])) if n.next is not None else ''
        s.emit(f'for ({init}; {c}; {nx})', d); s.sub(n.stmt if n.stmt is not None else A.EmptyStatement(), d)
        s.scopes.pop()
    def s_Break(s, n, d): s.emit('break;', d)
    def s_Continue(s, n, d): s.emit('continue;', d)
    def s_Goto(s, n, d): s.emit(f'goto {n.name};', d)
    def s_Return(s, n, d):
        if n.expr is None: s.emit('return;', d); return
        e = s.ex(n.expr)
        if s.ret == VOID: s.emit(e.code + ';', d); s.emit('return;', d); return
        s.emit(f'return {conv(e, s.ret).code};', d)
    def s_Label(s, n, d):
        s.emit(n.name + ':', d - 1 if d > 2 else d)
        k = len(s.lines)
        x = n.stmt
        if isinstance(x, (A.Decl, A.DeclList)): s.emit(';', d)
        s.st(x, d)
        if len(s.lines) == k: s.emit(';', d)
    def s_Switch(s, n, d):
        e = s.ex(n.cond); e = as_int(e)
        s.emit(f'switch ({e.code})', d); s.emit('{', d); s.scopes.append({})
        items = n.stmt.block_items or []
        for i, c in enumerate(items):
            if not isinstance(c, (A.Case, A.Default)):
                raise Bad('statement in a switch before its cases')
            lab = lambda c: 'default' if isinstance(c, A.Default) else 'case ' + s.label(c.expr, e.t)
            s.emit(lab(c) + ':', d + 1)
            stm = [x for x in c.stmts or [] if not isinstance(x, A.EmptyStatement)]
            if not stm and i + 1 < len(items): continue
            if len(stm) == 1 and isinstance(stm[0], A.Compound): stm = stm[0].block_items or []
            elif len(stm) == 2 and isinstance(stm[0], A.Compound) and isinstance(stm[1], A.Break): stm = (stm[0].block_items or []) + [stm[1]]
            decl = any(isinstance(x, A.Decl) for x in stm) and not s.hoist
            if decl: s.emit('{', d + 1); s.scopes.append({})
            k = len(s.lines)
            s.body(stm, d + 2)
            if not ends(stm):
                s.emit('break;' if i + 1 == len(items) else f'goto {lab(items[i + 1])};', d + 2)
            if len(s.lines) == k + 2 and not decl and len(s.lines[k]) < 110 and re.fullmatch(r'\s*(return|break|goto [\w. ]+);', s.lines[k + 1]) and not s.lines[k].rstrip().endswith((':', '}', '{')):
                s.lines[k - 1:] = [s.lines[k - 1] + ' ' + s.lines[k].strip() + ' ' + s.lines[k + 1].strip()]
            elif len(s.lines) == k + 1 and not decl: s.lines[k - 1:] = [s.lines[k - 1] + ' ' + s.lines[k].strip()]
            if decl: s.scopes.pop(); s.emit('}', d + 1)
        s.scopes.pop(); s.emit('}', d)
    def label(s, n, t):
        e = s.ex(n)
        if e.const is None: raise Bad('case ' + e.code)
        return conv(e, t).code
    def decl(s, x):
        t = ctype(x.type)
        name = nm(x.name)
        if t[0] == 'a':
            if t[2] is None: t = ('a', t[1], len(x.init.exprs))
            s.scopes[-1][x.name] = E(name, P(t[1]), size=sizeof(t))
            if x.init is not None:
                return P(t[1]), name, f'stackalloc {cs(t[1])}[] {{ {", ".join(conv(s.ex(i), t[1]).code for i in x.init.exprs)} }}'
            return P(t[1]), name, f'stackalloc {cs(t[1])}[{t[2]}]'
        init = None
        if x.init is not None:
            init = (s.unit.init(s, t, x.init) if isinstance(x.init, A.InitList) else conv(s.ex(x.init), t)).code
        s.scopes[-1][x.name] = E(name, t, lv='fixed')
        return t, name, init
    def s_DeclList(s, n, d):
        for x in n.decls: s.st(x, d)
    def s_Decl(s, x, d):
        if 'static' in (x.storage or []):
            s.scopes[-1][x.name] = s.unit.static(s, x, s.name); return
        t, name, init = s.decl(x)
        if s.hoist and t[0] != 'a':
            name = s.hoist_as(x.name, name, t)
            if init is not None: s.emit(f'{name} = {init};', d)
            return
        if s.zero and init is None: init = 'default'
        s.emit(f'{cs(t)} {name}' + (f' = {init};' if init is not None else ';'), d)
    def hoist_as(s, was, name, t):
        base, k = name, 1
        while s.top.get(name, t) != t: k += 1; name = f'{base}_{k}'
        if name not in s.top: s.hoisted.append(f'{cs(t)} {name} = {"null" if t[0] == "p" else "default" if t[0] == "s" else "false" if t == BOOL else 0};')
        s.top[name] = t; s.scopes[-1][was] = E(name, t, lv='fixed')
        return name

    def translate(s):
        f = s.node.decl.type
        names, types = params(f)
        s.ret = ctype(f.type)
        rename(s.node)
        names = [p.name for p in (f.args.params if f.args else []) if getattr(p, 'name', None)]
        if restructure(s.node): s.hoist = True
        s.scopes = [{n: E(nm(n), t, lv='fixed') for n, t in zip(names, types)}, {}]
        s.body(s.node.body.block_items or [], 2)
        gone = set(re.findall(r'goto (\w+);', '\n'.join(s.lines)))
        s.lines = [l for l in s.lines if not (m := re.fullmatch(r' *(\w+):', l)) or m[1] in gone or m[1] == 'default']
        head = f'public static {cs(s.ret)} {s.unit.fname(s.name)}({", ".join(cs(t) + " " + nm(n) for t, n in zip(types, names))})'
        return head, ['        ' + h for h in s.hoisted] + s.lines

def cond_int(e): return e
def ends(stm):
    if not stm: return False
    x = stm[-1]
    if isinstance(x, (A.Break, A.Return, A.Goto, A.Continue)): return True
    if isinstance(x, A.Compound): return ends(x.block_items or [])
    if isinstance(x, A.Label): return ends([x.stmt])
    if isinstance(x, A.If): return x.iffalse is not None and ends([x.iftrue]) and ends([x.iffalse])
    if isinstance(x, (A.While, A.DoWhile)) and isinstance(x.cond, A.Constant) and x.cond.value != '0': return not has_break(x.stmt)
    return False
def has_break(n):
    if isinstance(n, A.Break): return True
    if isinstance(n, (A.While, A.DoWhile, A.For, A.Switch)): return False
    return any(has_break(c) for _, c in n.children())

# ---- names: C# has no second variable of a name in an inner block
def rename(fn):
    def declared(n):
        if isinstance(n, A.Compound): items = n.block_items or []
        elif isinstance(n, A.For): return [d.name for d in n.init.decls] if isinstance(n.init, A.DeclList) else []
        else: items = []
        out = []
        for i in items:
            while isinstance(i, (A.Label, A.Case, A.Default)):
                i = i.stmt if isinstance(i, A.Label) else (i.stmts or [None])[0]
            if isinstance(i, A.Decl): out.append(i.name)
        return out
    used = {}
    def walk(n, outer, names):
        if isinstance(n, (A.Compound, A.For)):
            outer = outer + [set(declared(n))]; names = dict(names)
        if isinstance(n, A.Decl) and n.name and not isinstance(n.type, A.FuncDecl):
            if n.init is not None: walk(n.init, outer, names)
            taken = any(n.name in o for o in outer[:-1]); k = n.name
            if taken:
                used[k] = used.get(k, 1) + 1; n.name = f'{k}_{used[k]}'
            names[k] = n.name
            return names
        if isinstance(n, A.StructRef): walk(n.name, outer, names); return names
        if isinstance(n, A.ID):
            n.name = names.get(n.name, n.name); return names
        if isinstance(n, A.FuncCall) and isinstance(n.name, A.ID) and n.name.name in ('FUNC16', 'offsetof'): return names
        for _, c in n.children():
            r = walk(c, outer, names)
            if isinstance(c, (A.Decl, A.DeclList, A.Label, A.Case, A.Default)): names.update(r)
        return names
    ps = [p.name for p in (fn.decl.type.args.params if fn.decl.type.args else []) if getattr(p, 'name', None)]
    walk(fn.body, [set(ps)], {p: p for p in ps})

# ---- gotos into blocks: the block is taken apart
def restructure(fn):
    changed, n = False, [0]
    new = lambda: (n.__setitem__(0, n[0] + 1), n[0])[1]
    not_ = lambda c: A.UnaryOp('!', c)
    label = lambda l: A.Label(l, A.EmptyStatement())
    def jumps(x, brk, cont, top=True):
        """break and continue of a loop that is no more."""
        for slot in x.__slots__:
            c = getattr(x, slot, None)
            for i, y in enumerate(c if isinstance(c, list) else [c]):
                if not isinstance(y, A.Node): continue
                r = y
                if isinstance(y, A.Break) and brk: r = A.Goto(brk)
                elif isinstance(y, A.Continue) and cont: r = A.Goto(cont)
                elif isinstance(y, (A.While, A.DoWhile, A.For)): continue
                elif isinstance(y, A.Switch): jumps(y, None, cont)
                else: jumps(y, brk, cont)
                if r is not y:
                    if isinstance(c, list): c[i] = r
                    else: setattr(x, slot, r)
    items = lambda s: (s.block_items or []) if isinstance(s, A.Compound) else [] if s is None else [s]
    def flat(s):
        k = new()
        if isinstance(s, A.Compound): return items(s)
        if isinstance(s, A.If):
            if s.iffalse is None: return [A.If(not_(s.cond), A.Goto(f'end_{k}'), None)] + items(s.iftrue) + [label(f'end_{k}')]
            return [A.If(not_(s.cond), A.Goto(f'else_{k}'), None)] + items(s.iftrue) + [A.Goto(f'end_{k}'), label(f'else_{k}')] + items(s.iffalse) + [label(f'end_{k}')]
        if isinstance(s, (A.While, A.DoWhile, A.For)):
            w = A.Compound(items(s.stmt)); jumps(w, f'end_{k}', f'next_{k}')
            stop = [A.If(not_(s.cond), A.Goto(f'end_{k}'), None)] if s.cond is not None and not (isinstance(s.cond, A.Constant)) else []
            if isinstance(s, A.While): return [label(f'next_{k}')] + stop + w.block_items + [A.Goto(f'next_{k}'), label(f'end_{k}')]
            if isinstance(s, A.DoWhile): return [label(f'again_{k}')] + w.block_items + [label(f'next_{k}'), A.If(s.cond, A.Goto(f'again_{k}'), None), label(f'end_{k}')]
            init = (s.init.decls if isinstance(s.init, A.DeclList) else [s.init]) if s.init is not None else []
            return init + [label(f'again_{k}')] + stop + w.block_items + [label(f'next_{k}')] + ([s.next] if s.next is not None else []) + [A.Goto(f'again_{k}'), label(f'end_{k}')]
        if isinstance(s, A.Switch):
            w = A.Compound(items(s.stmt)); jumps(w, f'end_{k}', None)
            table = []
            def cases(x):
                for slot in x.__slots__:
                    c = getattr(x, slot, None)
                    if isinstance(c, list):
                        out = []
                        for y in c:
                            if isinstance(y, (A.Case, A.Default)):
                                l = f'case_{k}_{len(table)}'
                                table.append((y.expr if isinstance(y, A.Case) else None, l))
                                z = A.Compound(y.stmts or []); cases(z)
                                out += [label(l)] + z.block_items
                            else:
                                if isinstance(y, A.Node) and not isinstance(y, A.Switch): cases(y)
                                out.append(y)
                        c[:] = out
                    elif isinstance(c, (A.Case, A.Default)): raise Bad('case without a block')
                    elif isinstance(c, A.Node) and not isinstance(c, A.Switch): cases(c)
            cases(w)
            sw = [A.Case(e, [A.Goto(l)]) if e is not None else A.Default([A.Goto(l)]) for e, l in table]
            if all(e is not None for e, _ in table): sw.append(A.Default([A.Goto(f'end_{k}')]))
            return [A.Switch(s.cond, A.Compound(sw))] + w.block_items + [label(f'end_{k}')]
        raise Bad('goto into ' + type(s).__name__)
    def splice(owner, target, parts):
        for slot in owner.__slots__:
            c = getattr(owner, slot, None)
            if c is target:
                setattr(owner, slot, A.Compound(parts)); return True
            if isinstance(c, list) and any(x is target for x in c):
                i = next(i for i, x in enumerate(c) if x is target)
                c[i:i + 1] = parts; return True
        return False
    def nested_case(n, sw=False):
        for _, c in n.children():
            if isinstance(c, A.Switch): yield from ((c,) if any(True for _ in inner(c.stmt)) else ()); yield from nested_case(c)
            else: yield from nested_case(c)
    def inner(comp):
        for it in comp.block_items or []:
            for y in (it.stmts or []) if isinstance(it, (A.Case, A.Default)) else [it]:
                yield from deep(y)
    def deep(y):
        if isinstance(y, (A.Case, A.Default)): yield y; return
        if isinstance(y, A.Switch): return
        for _, c in y.children(): yield from deep(c)
    while True:
        chain = {}   # node -> parent
        labels, gotos = {}, []
        def walk(x, up):
            for _, c in x.children():
                chain[id(c)] = (x, c)
                if isinstance(c, A.Label): labels[c.name] = c
                if isinstance(c, A.Goto): gotos.append(c)
                walk(c, x)
        walk(fn.body, None)
        for l in labels.values():   # a label on a label or a block: an empty statement carries it
            if isinstance(l.stmt, (A.Label, A.Compound, A.Case)) or type(l.stmt).__name__ == 'Decl':
                owner = chain[id(l)][0]; st = l.stmt; l.stmt = A.EmptyStatement()
                splice(owner, l, [l] + [st]); break
        else:
            todo = None
            for sw in nested_case(fn.body): todo = sw; break
            if todo is None:
                for g in gotos:
                    if g.name not in labels: raise Bad('no label ' + g.name)
                    home = chain[id(labels[g.name])][0]
                    if isinstance(home, (A.Case, A.Default)): home = chain[id(home)][0]
                    x = g
                    while x is not None and x is not home: x = chain[id(x)][0] if id(x) in chain else None
                    if x is None:
                        todo = home
                        up = chain.get(id(home))
                        if isinstance(home, A.Compound) and up and not isinstance(up[0], (A.Compound, A.Case, A.Default)) : todo = up[0]
                        break
            if todo is None: return changed
            owner = chain[id(todo)][0]
            if not splice(owner, todo, flat(todo)): raise Bad('cannot take apart')
            changed = True

# ---------------------------------------------------------------- files
class Unit:
    def __init__(s, f):
        s.file, s.bank = f, {'snes/dsp.c': 'SoundChip', 'spc_player.c': 'SoundPlayer'}.get(f, f[3:5].upper())
        s.statics, s.funcs, s.fields, s.calls, s.names, s.rom, s.owned, s.meta = {}, {}, [], {}, {}, set(), set(), {}
    def fname(s, k): return nm(s.names.get(k) or CONFIG['rename'].get(k, k))
    def romname(s, k): s.rom.add(k); return k
    def init(s, fun, t, n):
        if t[0] == 's':
            fields = structs[t[1]][2]; parts = []
            if not isinstance(n, A.InitList): return conv(fun.ex(n), t)
            of = {g: ft for g, ft, _ in fields}
            for (g, ft, _), v in zip(fields, n.exprs):
                if isinstance(v, A.NamedInitializer): g = v.name[0].name; ft, v = of[g], v.expr
                parts.append(f'{nm(g)} = {(s.init(fun, ft, v) if isinstance(v, A.InitList) else conv(fun.ex(v), ft)).code}')
            return E(f'new {t[1]} {{ {", ".join(parts)} }}', t)
        if isinstance(n, A.InitList): return conv(fun.ex(n.exprs[0]), t)
        return conv(fun.ex(n), t)
    def static(s, fun, x, where):
        """A variable or table outside the stack: native memory, so that it has an address."""
        t = ctype(x.type); name = x.name
        quals = getattr(x, 'quals', []) or []
        y = x.type
        while not isinstance(y, A.TypeDecl): quals = quals + (getattr(y, 'quals', None) or []); y = y.type
        quals = quals + (y.quals or [])
        const = 'const' in quals
        base = re.sub(r'_\d+$', '', name) if where and s.owned.__contains__(name) else name
        cname = name
        if cname in taken: cname = (where + '_' if where else 'Bank' + s.bank + '_') + name
        while cname in taken: cname += '_'
        taken.add(cname)
        if t[0] == 'a':
            el = t[1]
            if el[0] == 'a':   # two dimensions: one table
                flatv = [v for row in x.init.exprs for v in row.exprs]; n2 = el[2] or len(x.init.exprs[0].exprs)
                vals = [conv(fun.ex(v), el[1]).code for v in flatv]
                s.fields.append(table(cs(el[1]), cname, vals, len(vals)))
                return E(cname, P(('a', el[1], n2)), size=len(vals) * sizeof(el[1]))
            vals = [s.init(fun, el, v) if isinstance(v, A.InitList) else E('null', el) if el[0] == 'p' and fun.ex(v).const == 0 else fun.ex(v) if el[0] == 'p' else conv(fun.ex(v), el) for v in (x.init.exprs if x.init is not None else [])]
            n = t[2] if t[2] is not None else len(vals)
            if el[0] == 'p' and el[1][0] == 'f':
                s.fields.append(lines(f'    private static readonly {cs(el)}[] {cname} =', [v.code for v in vals]))
                return E(cname, P(el), size=n * 8)
            if el[0] == 'p' and el[1][0] == 'p' and el[1][1][0] == 'f':
                s.fields.append(lines(f'    private static readonly {cs(el[1])}[][] {cname} =', [v.code for v in vals]))
                return E(cname, P(el), size=n * 8)
            if el[0] == 'p': raise Bad('table of pointers ' + name)
            s.fields.append(table(cs(el), cname, [v.code for v in vals], n))
            return E(cname, P(el), size=n * sizeof(el))
        if t[0] == 's':
            v = s.init(fun, t, x.init).code if x.init is not None else ''
            s.fields.append(f'    {"private" if const else "public"} static readonly {cs(t)}* {cname} = Table<{cs(t)}>({"[" + v + "], " if v else ""}1);')
            return E('*' + cname, t, 14, lv='fixed', addr=cname)
        v = conv(fun.ex(x.init), t).code if x.init is not None else None
        if const and v is not None and is_int(t):
            s.fields.append(f'    private static readonly {cs(t)} {cname} = {v};')
            return E(cname, t)
        s.fields.append(f'    public static {cs(t)} {cname}{" = " + v if v else ""};')
        return E(cname, t)
taken = set()
def lines(head, vals, width=118):
    one = f'{head} [{", ".join(vals)}];'
    if len(one) <= width: return one
    out, cur = [head, '    ['], '       '
    for v in vals:
        if len(cur) + len(v) + 2 > width and cur.strip(): out.append(cur); cur = '       '
        cur += ' ' + v + ','
    return '\n'.join(out + [cur, '    ];'])
def table(t, name, vals, n):
    if not vals: return f'    private static readonly ConstTable<{t}> {name} = Table<{t}>({n});'
    r = lines(f'    private static readonly ConstTable<{t}> {name} = Table<{t}>(', vals)
    return re.sub(r'\];$', f'], {n});', r.replace('( [', '([').replace('(\n    [', '([')) if len(vals) < n else re.sub(r'\];$', ']);', r.replace('( [', '([').replace('(\n    [', '(['))

print('reading')
ast = parser.parse(HEAD1 + '\n' + HEAD2)
split = 0
inline = []
for x in ast.ext:
    if isinstance(x, A.Typedef):
        if x.name in BUILTIN: continue
        pack = 8 if x.name.startswith('Enemy_') else 1
        t = ctype(x.type, pack)
        if t[0] == 's' and t[1] is None: continue
        typedefs[x.name] = t
    elif isinstance(x, A.FuncDef): inline.append(x); funcs[x.decl.name] = (ctype(x.decl.type.type), params(x.decl.type)[1])
    elif isinstance(x, A.Decl):
        if isinstance(x.type, A.FuncDecl): funcs[x.name] = (ctype(x.type.type), params(x.type)[1])
        elif isinstance(x.type, (A.Struct, A.Union)):
            if x.type.decls is not None: layout(x.type, x.type.name, 8 if x.type.name.startswith('Enemy_') else 1)
        elif isinstance(x.type, A.Enum): add_enum(x.type)
print(len(structs), 'structs,', len(enums), 'constants,', len(funcs), 'functions declared')

typenames = [t for t in typedefs if t not in BUILTIN]
in_headers = set(funcs)
units, bodies, addresses = [], [], {}
TYPENAMES = PRE + ''.join(f'typedef struct {t} {t};\n' for t in typenames if typedefs[t][0] == 's') + \
    '\n'.join(re.findall(r'typedef \w+ \w+\([^)]*\);', HEAD1)) + '\ntypedef int SnesRegs;\n' + ''.join(f'typedef int {t};\n' for t in typenames if typedefs[t] == S32 and t != 'SnesRegs')
for f in sources:
    raw = sound(f) if f in SOUND else read(f); u = Unit(f); units.append(u)
    for m in re.finditer(r'^[\w \*]*?\b(\w+)\([^;{]*\) \{[^\S\n]*//\s*(0x[0-9A-Fa-f]{6})\b', raw, re.M): addresses[m[1]] = m[2]
    text = directives(strip(raw), f)
    try: ex = parser.parse(TYPENAMES + text).ext
    except Exception as b:
        at = re.search(r':(\d+):', str(b)); print(f, b)
        if at: print('\n'.join((TYPENAMES + text).split('\n')[int(at[1]) - 6:int(at[1]) + 1]))
        sys.exit(1)
    skip = len(parser.parse(TYPENAMES).ext)
    u.ast = ex[skip:]
    for x in ex[skip:]:
        if isinstance(x, A.Typedef): typedefs[x.name] = ctype(x.type)
        elif isinstance(x, A.FuncDef):
            g = (ctype(x.decl.type.type), params(x.decl.type)[1]); n = x.decl.name
            u.funcs[n] = g
            if 'static' not in x.decl.storage: funcs[n] = g
            if n in taken:
                u.names[n] = n + '_' + u.bank; print('  twice:', n, f)
            taken.add(u.names.get(n, n))
        elif isinstance(x, A.Decl) and isinstance(x.type, A.FuncDecl):
            u.funcs.setdefault(x.name, (ctype(x.type.type), params(x.type)[1]))
            if x.name not in funcs: funcs[x.name] = u.funcs[x.name]
for x in inline: taken.add(x.decl.name)
taken |= set(romtables)
romtables['kBlockShotBombedReactionShootablePlm'] = ('uint16', 0x949ea6, 'sm_94.c', False)
romtables['kDeadMonsters_TileData'] = ('uint8', 0xB70000 | enums['addr_kDeadMonsters_TileData'], 'sm_a9.c', False)

types_of = lambda x: (ctype(x.decl.type.type), params(x.decl.type)[1], 'static' in x.decl.storage or 'inline' in x.decl.funcspec)
# A table of functions at a place that the data says: a patch's data can say one that is not there. Not where a mask or a check already keeps it in
FUNCTIONS = set()
def within(line, body):
    for m in reversed(list(re.finditer(r'(\w+)\[', line))):
        if m[1] not in FUNCTIONS or m[1] + '.Length' in body: continue
        end, deep = m.end(), 1
        while deep: deep += {'[': 1, ']': -1}.get(line[end], 0); end += 1
        at = line[m.end():end - 1]
        if line[end:end + 1] == '(' and not re.search(r'& (0x)?[0-9A-Fa-f]+$|>> 12$|>> 4$|^\d+$', at):
            line = f'{line[:m.end()]}Within({at}, {m[1]}.Length){line[end - 1:]}'
    return line

def cover(n, body):
    """To see what a test reaches: every block of the function says so (SmDiff writes GameCode.Reached to a file)."""
    out = [f'        Reached.Add("{n}");']
    for i, l in enumerate(body):
        out.append(l)
        if l.strip() == '{' and not re.match(r'\s*switch', body[i - 1]) : out.append(f'Reached.Add("{n}:{i}");')
    return out
def numbers(n, body):
    """The numbers in a function's code that fans' patches change: asked for by their address ("1/2": the first of two that are the same)."""
    todo = CONFIG['numbers'].get(n)   # address: value, and then "byte", or "short" where C# must be told
    if not todo: return body
    t, puts = '\n'.join(body), []
    for address, what in todo.items():
        value, *more = what.split()
        name, place = 'Code8' if 'byte' in more else '(short)Code' if 'short' in more else 'Code', next((x for x in more if '/' in x), '1/1')
        value, (at, of) = int(value), map(int, place.split('/'))
        found = [(m, below) for m in re.finditer(r'(?<![\w.])(-?)(0x[0-9A-Fa-f]+|\d+)(?![\w.])', t)
                 for below in [m[1] == '-' and -int(m[2], 0) & 0xffff == value and value > 0x7fff] if below or int(m[2], 0) == value]
        if len(found) != of: raise SystemExit(f'number {what} of {n}: {len(found)} places')
        m, below = found[at - 1]
        puts.append((m.start() if below else m.start(2), m.end(), f'(short){name}(0x{address}, {value})' if below else f'{name}(0x{address}, {m[2]})'))
    for start, end, new in sorted(puts, reverse=True): t = t[:start] + new + t[end:]
    return t.split('\n')
problems = 0
def do(u, nodes):
    global problems
    out = []
    for x in nodes:   # tables first: functions use them
        if isinstance(x, A.Decl) and not isinstance(x.type, (A.FuncDecl, A.Struct, A.Union, A.Enum)):
            if 'extern' in x.storage: continue
            try:
                e = u.static(Fun(u, None, None), x, None); u.statics[x.name] = e
                if 'static' not in x.storage: globals_[x.name] = e
            except Bad as b: problems += 1; print(f'{u.file} {x.name}: {b}')
    for i, x in enumerate(u.fields):
        for old, new in CONFIG['table patches'].items(): u.fields[i] = x = x.replace(old, new)
    u.fields.append('')
    for x in nodes:
        if not isinstance(x, A.FuncDef): continue
        n = x.decl.name
        if n in SIGS or n in CONFIG['by hand'] or 'm_' + n.strip('_') in dir(Fun): continue
        fun = Fun(u, n, x)
        k = len(u.fields)
        try: head, body = fun.translate()
        except (Bad, KeyError, AttributeError, TypeError, IndexError) as b:
            problems += 1; print(f'{u.file} {n}: {type(b).__name__} {b}')
            if '-v' in sys.argv: raise
            continue
        own = u.fields[k:]; del u.fields[k:]
        for old, new in CONFIG['patches'].get(n, []):
            t = '\n'.join(body)
            if t.count(old) != 1: raise SystemExit(f'patch of {n}: {t.count(old)} places')
            body = t.replace(old, new).split('\n')
        body = numbers(n, body)
        # Where each sprite is, for the wide picture: the console keeps nine bits of it
        if body:
            t = '\n'.join(body)
            offset = re.search(r'^ *(?:ushort|int) x = .*(Word\(\w+(?: \+ 0)?\))', t, re.M)   # of a list's sprite from its centre
            body = re.sub(r'^( *)(?:\*\(ushort\*\)&)?(\w+)->xcoord = \((?:byte|ushort)\)(.+);$',
                          lambda m: f'{m[0]}\n{m[1]}View.Sprite({m[2]}, {m[3]}{", " + offset[1] if offset else ""});', t, flags=re.M).split('\n')
        if '--cover' in sys.argv: body = cover(n, body)
        u.meta[n] = (fun, types_of(x))
        out.append((n, own, head + (f'  // {addresses[n]}' if n in addresses else ''), body))
    u.out = out

# globals of all files are known before any function
for u in units:
    for x in u.ast:
        if isinstance(x, A.Decl) and not isinstance(x.type, (A.FuncDecl, A.Struct, A.Union, A.Enum)) and 'static' not in x.storage and 'extern' not in x.storage:
            t = ctype(x.type)
            if t[0] == 's': globals_[x.name] = E('*' + x.name, t, 14, lv='fixed', addr=x.name)
            elif t[0] == 'a': globals_[x.name] = E(x.name, P(t[1]), size=1)
            else: globals_[x.name] = E(x.name, t)
helpers = Unit('sm_00.c'); helpers.bank = 'Helpers'; units.insert(0, helpers); helpers.ast = inline

# What is assigned through LOBYTE and the like: the reference in place of the value
old_assign, old_unary = Fun.x_Assignment, Fun.x_UnaryOp
def writable(self, n):
    if isinstance(n, A.FuncCall) and isinstance(n.name, A.ID):
        e = self.ex(n); w = getattr(e, 'write', None)
        if w and w[0]: return E(w[0], e.t, 14 if w[0][0] == '*' else 15, lv=w[1])
    return None
def x_Assignment(self, n):
    w = writable(self, n.lvalue)
    if not w: return old_assign(self, n)
    keep, self.x_Fixed = getattr(self, 'x_Fixed', None), lambda _: w
    return old_assign(self, A.Assignment(n.op, Fixed(), n.rvalue))
class Fixed(A.Node):
    __slots__ = ('coord', '__weakref__')
    def __init__(s): s.coord = None
    def children(s): return ()
def x_UnaryOp(self, n):
    if n.op in ('++', '--', 'p++', 'p--', '&'):
        w = writable(self, n.expr)
        if w:
            self.x_Fixed = lambda _: w
            return old_unary(self, A.UnaryOp(n.op, Fixed()))
    return old_unary(self, n)
Fun.x_Assignment, Fun.x_UnaryOp = x_Assignment, x_UnaryOp

print('translating')
for u in units: do(u, u.ast)

# ---------------------------------------------------------------- what is really used
every = {n: (u, n) for u in units for n, *_ in u.out}
roots = CONFIG['roots']
if roots:
    want, todo = set(), list(roots)
    text = {n: '\n'.join(own + body) for u in units for n, own, head, body in u.out}
    word = {n: set(re.findall(r'\b\w+\b', re.sub(r'\bFn\.\w+', '', t))) for n, t in text.items()}
    tabs = {}
    for u in units:
        for fl in u.fields:
            m = re.search(r'\b(\w+) =', fl)
            if m: tabs[m[1]] = set(re.findall(r'\b\w+\b', fl))
    cs2c = {u.fname(n): n for u in units for n, *_ in u.out}
    while todo:
        n = todo.pop()
        if n in want: continue
        want.add(n)
        ws = set(word.get(n, ()))
        for _ in range(2):   # tables, and tables of tables
            for w in list(ws):
                if w in tabs: ws |= tabs[w]
        todo += [cs2c[w] for w in ws if w in cs2c and cs2c[w] not in want]
else: want = set(every)
print(len(want), 'of', len(every), 'functions used,', problems, 'problems')

HEADER = '''// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

'''
os.makedirs(OUT, exist_ok=True)
FUNCTIONS.update(re.findall(r'delegate\*<.*>\[\] (\w+) =', '\n'.join('\n'.join(u.fields) + '\n' + '\n'.join('\n'.join(own) for _, own, _, _ in u.out) for u in units)))
for u in units:
    body = []
    kept = [(n, own, h, b) for n, own, h, b in u.out if n in want]
    alltext = '\n'.join('\n'.join(own + b) for _, own, _, b in kept)
    used = set(re.findall(r'\w+', alltext))
    for x in reversed([x for x in u.fields if x]):
        if re.search(r'\b(\w+)( =|;)', x)[1] in used: used |= set(re.findall(r'\w+', x))
    fl = [x for x in u.fields if x and (re.search(r'\b(\w+)( =|;)', x)[1] in used or 'public static' in x)]
    for r in sorted(k for k in u.rom if k in used):
        t, a, _, star = romtables[r]
        if r not in done_rom if 'done_rom' in globals() else True:
            globals().setdefault('done_rom', set()).add(r)
            if star: fl.append(f'    private static ref {cs(typedefs[t])} {r} => ref *({cs(typedefs[t])}*)RomPtr(0x{a:06X});'); continue
            fl.append(f'    private static {cs(typedefs[t])}* {r} => {"" if t == "uint8" else "(" + cs(typedefs[t]) + "*)"}RomPtr(0x{a:06X});')
    parts = fl + [''] if fl else []
    for n, own, h, b in kept:
        b = [within(line, '\n'.join(b)) for line in b]
        parts += own + (['    ' + h.replace('  //', '  //')] + ['    {'] + b + ['    }', ''])
    if not kept and not fl: continue
    while parts and not parts[-1]: parts.pop()
    name = f'Bank{u.bank}.cs' if len(u.bank) == 2 else u.bank + '.cs'
    with open(OUT + name, 'w', encoding='utf-8', newline='\n') as o:
        text = '\n'.join(parts)
        o.write(HEADER + CONFIG['summaries'].get(u.bank, '') + f'public static unsafe partial class {"SoundPlayer" if u.file in SOUND else "GameCode"}\n{{\n' + text + '\n}\n')

# A table checks its ends, except where its address is taken
texts = {f: open(OUT + f, encoding='utf-8').read() for f in os.listdir(OUT)}
tables = {t for text in texts.values() for t in re.findall(r'readonly ConstTable<\w+> (\w+)', text)}
for f, text in texts.items():
    new = re.sub(r'(&)?(?<!> )\b(\w+)\b(?!\.At)(\[)?', lambda m: m[0] if m[2] not in tables or m[3] and not m[1] else f'{m[1] or ""}{m[2]}.At{m[3] or ""}', text)
    new = re.sub(r'\(\(byte\*\)&(\w+)\.At\[(\d+)\] \+ ([^()]*)\)', lambda m: f'({m[1]}.Bytes({2 * int(m[2])} + {m[3]}))', new)   # tables of words only
    new = re.sub(r'\(\(byte\*\)(\w+)\.At \+ ([^()]*)\)', r'\1.Bytes(\2)', new)
    new = re.sub(r'\*\((\w+)\.At \+ ([^()]*)\)', r'\1[\2]', new)
    new = re.sub(r'&(g_byte_\w+)\.At\[((?:[^\[\]]|\[[^\]]*\])*)\]', r'\1.Bytes(\2)', new)
    # Where the ROM has it (tables.json, by tools/RomMap): filled from the game's data, which a patch may have changed
    for name, at in TABLES.get(f[4:-3], {}).items():
        new, n = re.subn(r'(readonly \S+ %s = Table<[^;]*)\);' % name, rf'\1, at: 0x{at});', new, count=1)
        if not n: print('no table', f, name)
    if new != text: open(OUT + f, 'w', encoding='utf-8', newline='\n').write(new)

# ---------------------------------------------------------------- structs and constants
alltext = '\n'.join(open(OUT + f, encoding='utf-8').read() for f in os.listdir(OUT))
used = set(re.findall(r'\w+', alltext))
hand = set(CONFIG['structs by hand'])
todo, need = [n for n in structs if (n in used or n in {k for _, k in variables.values()}) and n not in hand and typedefs.get(n, ('s', n))[0] == 's'], []
while todo:
    n = todo.pop()
    if n in need: continue
    need.append(n)
    for _, t, _ in structs[n][2]:
        while t[0] in 'pa': t = t[1]
        if t[0] == 's' and t[1] not in need and t[1] not in hand: todo.append(t[1])
with open('src/Norforge.Game/Game/Structs.cs', 'w', encoding='utf-8', newline='\n') as o:
    o.write('// Generated by tools/Translate from the headers of sm (MIT, see THIRD-PARTY-NOTICES.txt).\nusing System.Runtime.InteropServices;\nusing static Norforge.SuperMetroid.Rtl;\n\nnamespace Norforge.SuperMetroid;\n')
    for n in structs:
        if n not in need: continue
        size, _, fields = structs[n]
        o.write(f'\n[StructLayout(LayoutKind.Explicit, Size = {size})]\npublic unsafe struct {n}\n{{\n')
        for f, t, at in fields:
            if re.fullmatch(r'(pad|gap|field_)\w*', f) and f not in used and t[0] == 'a': continue
            if t[0] == 'a':
                el = t[1]
                o.write(f'    public {cs(el)}* {nm(f)} => ({cs(el)}*)((byte*)Ptr(ref this) + {at});   // {t[2]}\n')
            else: o.write(f'    [FieldOffset({at})] public {cs(t)} {nm(f)};\n')
        o.write('}\n')
# The numbers in the game's program that are asked for by their address, each with the function it is in
starts = sorted({int(a, 16) for a in re.findall(r'const uint \w+ = 0x([0-9A-F]{6});', open('src/Norforge.Game/Game/Names.cs', encoding='utf-8').read())} | {int(a, 16) for a in addresses.values()})
asked = {}
for f in glob.glob('src/Norforge.Game/Game/**/*.cs', recursive=True):
    for size, a, v in re.findall(r'\bCode(8?)\(0x([0-9A-F]{6}), (\w+)\)', open(f, encoding='utf-8').read()):
        if asked.setdefault(int(a, 16), (int(v, 0), 1 if size else 2))[0] != int(v, 0): raise SystemExit(f'number {a}: two values')
with open('src/Norforge.Game/Game/CodeNumbers.cs', 'w', encoding='utf-8', newline='\n') as o:
    o.write('// Generated by tools/Translate: all that Rtl.Code is asked for.\nnamespace Norforge.SuperMetroid;\n\n'
            '/// <param name="At">The instruction\'s address: the number is after its first byte.</param>\n/// <param name="From">The function it is in.</param>\n/// <param name="To">The one after.</param>\n'
            'internal readonly record struct CodeNumber(uint At, ushort Usual, int Size, uint From, uint To);\n\ninternal static class CodeNumbers\n{\n    public static readonly CodeNumber[] All = [\n')
    for a, (v, size) in sorted(asked.items()):
        i = bisect.bisect(starts, a)
        o.write(f'        new(0x{a:06X}, {v}, {size}, 0x{starts[i - 1]:06X}, 0x{starts[i]:06X}),\n')
    o.write('    ];\n}\n')
known = set(re.findall(r'const \w+ (\w+) =', open('src/Norforge.Game/Game/Names.cs', encoding='utf-8').read()))
extra = [n for n in sorted(set(re.findall(r'\bFn\.(\w+)', alltext))) if n not in known]
with open('src/Norforge.Game/Game/Constants.cs', 'w', encoding='utf-8', newline='\n') as o:
    o.write('// Generated by tools/Translate from the headers of sm (MIT, see THIRD-PARTY-NOTICES.txt).\nusing static Norforge.SuperMetroid.Rtl;\n\nnamespace Norforge.SuperMetroid;\n\n'
            '/// <summary>The game\'s numbers with a name; addr_: where things are in the ROM, without the bank.</summary>\npublic static class Const\n{\n')
    for n, v in enums.items():
        if n in used and n not in known: o.write(f'    public const int {n} = {v if v < 0 or v < 256 else hex(v)};\n')
    o.write('}\n')
if extra: print('not in Names.cs:', extra)

# ---------------------------------------------------------------- for SmDiff: every function, to be called in C and in C#
c_out, cs_out, count = [], [], 0
statics = {m for f in glob.glob('external/sm/src/sm_*.c') for m in re.findall(r'^static [^=;{}()]*?(\w+)\([^{}]*?\);', open(f, encoding='utf-8', errors='replace').read(), re.M)}   # by an earlier line
C_NAMES = {U8: 'uint8', S8: 'int8', U16: 'uint16', S16: 'int16', U32: 'uint32', S32: 'int32', BOOL: 'bool', VOID: 'void'}
c_name = lambda t: C_NAMES.get(t) or ('void *' if t[0] == 'p' and t[1][0] == 's' else c_name(t[1]) + ' *' if t[0] == 'p' else t[1])
wrap_ = {'v': lambda c: f'{c}; return 0;', 'i': lambda c: f'return (uint32){c};', 'b': lambda c: f'return {c};', 'p': lambda c: f'return (uint64){c};'}
for u in units:
    if u is helpers or u.file in SOUND: continue
    for n, own, h, b in u.out:
        fun, (ret, types, static) = u.meta[n]
        if n not in want or static or n in statics or any(t[0] not in 'ip' for t in types) or ret[0] == 's' and ret[1] not in ('PairU16', 'Point16U'): continue
        cargs = ', '.join(f'a[{i}]' if t[0] == 'i' else f'(void *)a[{i}]' for i, t in enumerate(types))
        call = f'{n}({cargs})'
        if n not in in_headers: c_out.append(f'{c_name(ret)} {n}({", ".join(map(c_name, types)) or "void"});')
        c_out.append(f'static uint64 F{count}(uint64 *a) {{ ' + (f'{ret[1]} r = {call}; return *(uint32 *)&r;' if ret[0] == 's' else wrap_[ret[0]](call)) + ' }')
        cargs = ', '.join(f'({cs(t)})a[{i}]' for i, t in enumerate(types)); call = f'GameCode.{u.fname(n)}({cargs})'
        body = {'v': f'{{ {call}; return 0; }}', 'i': f'=> (uint){call};', 'b': f'=> {call} ? 1u : 0;', 'p': f'=> (ulong){call};', 's': f'{{ var r = {call}; return *(uint*)&r; }}'}[ret[0]]
        cs_out.append((f'    private static ulong F{count}(ulong* a) {body}',
            f'        new("{n}", 0x{u.bank}, "{"".join({1: "b", 2: "w", 4: "l", 8: "l"}[t[1]] if t[0] == "i" else "p" if is_int(t[1]) else "s" for t in types)}", &F{count}, '
            f'[{", ".join(f"{a}, {z}" for a, z in sorted(fun.uses))}], [{", ".join(map(str, sorted(fun.fields)))}], [{", ".join(str(v) + ("u" if v > 0x7fffffff else "") for v in sorted(fun.values))}]),'))
        count += 1
with open('native/smref_functions.c', 'w', encoding='utf-8', newline='\n') as o:
    o.write('// Generated by tools/Translate: sm\'s functions, for tools/SmDiff to call with the same arguments as the C# ones.\n#include "ida_types.h"\n#include "variables.h"\n#include "enemy_types.h"\n#include "sm_rtl.h"\n#include "funcs.h"\n' + '\n'.join(c_out) +
            f'\nuint64 (*const kFunctions[{count}])(uint64 *) = {{\n' + ' '.join(f'F{i},' for i in range(count)) + '\n};\n')
with open('tools/SmDiff/Functions.cs', 'w', encoding='utf-8', newline='\n') as o:
    o.write('// Generated by tools/Translate: the game\'s functions, for RandomCalls. In the order of native/smref_functions.c.\nusing Norforge.SuperMetroid;\n\n'
            '/// <param name="Uses">Places in memory it names, each with its size; below 0: a table of such.</param>\n/// <param name="Fields">Of an enemy.</param>\n/// <param name="Values">Its numbers: what it may compare with.</param>\n'
            'internal sealed unsafe record Function(string Name, int Bank, string Arguments, nint Call, int[] Uses, int[] Fields, uint[] Values)\n{\n    public Function(string name, int bank, string arguments, delegate*<ulong*, ulong> call, int[] uses, int[] fields, uint[] values) : this(name, bank, arguments, (nint)call, uses, fields, values) { }\n}\n\n'
            'internal static unsafe class Functions\n{\n    public static readonly Function[] All =\n    [\n' + '\n'.join(e for _, e in cs_out) + '\n    ];\n\n' + '\n'.join(f for f, _ in cs_out) + '\n}\n')
print(count, 'functions to call')
