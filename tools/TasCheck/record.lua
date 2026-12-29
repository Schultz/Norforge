-- For lsnes: plays a movie of Super Metroid and writes, for tools/TasCheck, what the game has in memory each time that it has
-- waited for the picture (one of Norforge's frames), and all of its memory in each room. Above it: folder, film; and to look at
-- differences, parts = {{from, to}, ...}: the waits of which the first 8 KB are kept too, in low.bin; it ends after the last.
local words = {0x8B,0x8F,0xDFE,0xE00,0x998,0x79B,0x78D,0xAF6,0xAFA,0xAF8,0xAFC,0x9C2,0x9C6,0x9CA,0x9CE,0x9D6,0x9A4,0x9A8,0x5E5,0x5B6,0x5B8,0x9DA,0x9DC,0x9DE,0x9E0,0xA1C,0x911,0x915,0xF8C,0xB42,0xB2E,0x93F,0x943}
local waits, dumps, notes = io.open(folder.."waits.bin","wb"), io.open(folder.."dumps.bin","wb"), io.open(folder.."notes.txt","w")
local char, floor, readword, frame = string.char, math.floor, memory.readword, movie.currentframe
local count, ready, room, before, last = 0, false, -1, 0, 0

local low = parts and io.open(folder.."low.bin","wb")

local function region(area, size, to)
  for at = 0, size - 1, 4096 do
    local n = math.min(4096, size - at)
    local t, s = memory.readregion(area, at, n), {}
    for i = 0, n - 1 do s[i + 1] = char(t[i]) end
    local file = to or dumps
    file:write(table.concat(s))
  end
end

local function waited()   -- 0x808348, at the end of WaitForNMI
  if not ready then return end
  count = count + 1
  local now, s = frame(), {}
  s[1] = char(now % 256, floor(now / 256) % 256, floor(now / 65536), 0)
  for i = 1, #words do local v = readword("WRAM", words[i]); s[i + 1] = char(v % 256, floor(v / 256)) end
  waits:write(table.concat(s))
  if parts and parts[1] and count > parts[1][1] then
    low:write(char(count % 256, floor(count / 256) % 256, floor(count / 65536), 0))
    region("WRAM", 0x2000, low)
    if count > parts[1][2] then table.remove(parts, 1); low:flush() end
  end
  local state, where = readword("WRAM", 0x998), readword("WRAM", 0x79B)
  if state == 8 and (before ~= 8 or where ~= room) then
    notes:write(string.format("dump %d wait %d movie %d room %04X\n", dumps:seek(), count - 1, now, where))
    region("WRAM", 0x20000); region("VRAM", 0x10000); region("CGRAM", 0x200); region("OAM", 0x220); region("SRAM", 0x2000)
    room = where
  end
  before = state
end

on_frame_emulated = function()
  if not ready then return end
  local now = frame()
  if now - last >= 2000 then last = now; notes:write(string.format("at %d of %d\n", now, movie.framecount())); notes:flush(); waits:flush() end
  if now >= movie.framecount() + 22000 or parts and not parts[1] then   -- to the end of the credits
    ready = false
    waits:close(); dumps:close(); notes:write("done\n"); notes:close()
    exec("quit-emulator /y")
  end
end
on_post_load = function() ready = true; notes:write("begun\n"); notes:flush(); memory2.ROM:registerexec(0x348, waited); exec("unpause-emulator") end
exec("enable-sound off")   -- at this speed it is only noise
exec("load-readonly "..film)
settings.set_speed("turbo")
