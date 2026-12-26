// The sm C code as a library: takes the place of its main.c (the SDL program), with no change to the rest.
//
// The PPU's traffic (register writes and reads, lines drawn, vblanks) is recorded in order, for the C# PPU to play
// again: native/build.ps1 compiles ppu.c with four functions renamed to *_org, and those here record, then call them.
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "types.h"
#include "sm_rtl.h"
#include "sm_cpu_infra.h"
#include "spc_player.h"
#include "snes/snes.h"
#include "snes/ppu.h"

#define API __declspec(dllexport)

// ---- What main.c owned ----
bool g_debug_flag;
bool g_is_turbo;
bool g_want_dump_memmap_flags;
bool g_new_ppu = true;
bool g_other_image;
struct SpcPlayer *g_spc_player;
int g_got_mismatch_count;
extern Snes *g_snes;
extern uint8 g_runmode;

static uint8 g_pixels[256 * 4 * 240];
static uint8 g_my_pixels[256 * 4 * 240];

void NORETURN Die(const char *error) {
  fprintf(stderr, "sm: fatal: %s\n", error);
  fflush(stderr);
  exit(1);
}
void Warning(const char *error) { fprintf(stderr, "sm: warning: %s\n", error); }

// One thread runs the game and makes its sound: nothing to lock.
void RtlApuLock(void) {}
void RtlApuUnlock(void) {}

// ---- The PPU's traffic ----
void ppu_write_org(Ppu *ppu, uint8_t adr, uint8_t val);
uint8_t ppu_read_org(Ppu *ppu, uint8_t adr);
void ppu_runLine_org(Ppu *ppu, int line);
void ppu_handleVblank_org(Ppu *ppu);

enum { kLog_Write = 0, kLog_Read = 1, kLog_Line = 2, kLog_Vblank = 3 };
static uint32 *g_log;
static size_t g_log_size, g_log_capacity;

static void Log(Ppu *ppu, uint32 kind, uint32 adr, uint32 val) {
  // With both versions run and compared, each has its own PPU: the one shown is the one recorded.
  if (ppu != g_snes->snes_ppu)
    return;
  if (g_log_size == g_log_capacity) {
    g_log_capacity = g_log_capacity ? g_log_capacity * 2 : 1 << 18;
    g_log = realloc(g_log, g_log_capacity * sizeof(uint32));
    if (!g_log) Die("out of memory");
  }
  g_log[g_log_size++] = kind << 16 | adr << 8 | val;
}

void ppu_write(Ppu *ppu, uint8_t adr, uint8_t val) { Log(ppu, kLog_Write, adr, val); ppu_write_org(ppu, adr, val); }
uint8_t ppu_read(Ppu *ppu, uint8_t adr) { Log(ppu, kLog_Read, adr, 0); return ppu_read_org(ppu, adr); }
void ppu_runLine(Ppu *ppu, int line) { Log(ppu, kLog_Line, 0, line); ppu_runLine_org(ppu, line); }
void ppu_handleVblank(Ppu *ppu) { Log(ppu, kLog_Vblank, 0, 0); ppu_handleVblank_org(ppu); }

// ---- The library ----

// mode: 0 both (the ROM's own code and the C, compared each frame), 1 the C alone, 2 the ROM's own code alone.
// Returns 0 on success. Saves are read and written in "saves", in the current directory.
API int smref_init(const char *rom_path, int mode) {
  g_runmode = mode;
  // The sound is always sm's C player. In mode 2 the ROM's own code would wait for ever on the emulated sound chip, which
  // only sm's audio thread ran: SnesInit patches the upload out instead, and that mode has no music.
  g_use_my_apu_code = true;
  if (!SnesInit(rom_path))
    return 1;
  g_snes->disableRender = false;   // sm leaves it as malloc gave it: its main.c sets it before each picture
  g_spc_player = SpcPlayer_Create();
  SpcPlayer_Initialize(g_spc_player);
  PpuBeginDrawing(g_snes->snes_ppu, g_pixels, 256 * 4, 0);
  PpuBeginDrawing(g_snes->my_ppu, g_my_pixels, 256 * 4, 0);
  RtlReadSram();
  return 0;
}

// Inputs: B Y Select Start Up Down Left Right A X L R, from bit 0.
API void smref_run_frame(int inputs) { RtlRunFrame(inputs); }

// 44100 Hz stereo; 735 samples is one frame.
API void smref_render_audio(int16 *buffer, int samples) {
  memset(buffer, 0, samples * 2 * sizeof(int16));
  RtlRenderAudio(buffer, samples, 2);
}

API const uint32 *smref_log(int *count) { *count = (int)g_log_size; return g_log; }
API void smref_log_clear(void) { g_log_size = 0; }

API uint8 *smref_ram(void) { return g_ram; }
API const uint8 *smref_pixels(void) { return g_pixels; }
API const uint16 *smref_vram(void) { return g_snes->snes_ppu->vram; }
API const uint16 *smref_cgram(void) { return g_snes->snes_ppu->cgram; }
API const uint16 *smref_oam(void) { return g_snes->snes_ppu->oam; }
API const uint8 *smref_high_oam(void) { return g_snes->snes_ppu->highOam; }
// Above 0 for 300 frames after the C and the ROM's own code disagreed (mode 0).
API int smref_mismatch(void) { return g_got_mismatch_count; }

// ---- The PPU alone, with no ROM (tools/SmDiff's random test) ----
API void smref_ppu_init(void) {
  g_snes = snes_init(g_ram);
  g_snes->openBus = 0;
  ppu_reset(g_snes->snes_ppu);
  PpuBeginDrawing(g_snes->snes_ppu, g_pixels, 256 * 4, 0);
}
API void smref_ppu_write(int adr, int val) { ppu_write(g_snes->snes_ppu, adr, val); }
API void smref_ppu_read(int adr) { ppu_read(g_snes->snes_ppu, adr); }
API void smref_ppu_line(int line) { ppu_runLine(g_snes->snes_ppu, line); }
API void smref_ppu_vblank(void) { ppu_handleVblank(g_snes->snes_ppu); }
