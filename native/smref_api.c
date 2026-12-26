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
#include "ida_types.h"
#include "variables.h"
#include "funcs.h"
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

enum { kLog_Write = 0, kLog_Read = 1, kLog_Line = 2, kLog_Vblank = 3, kLog_Apu = 4, kLog_ApuUpload = 5, kLog_SaveFile = 6 };
static uint32 *g_log;
static size_t g_log_size, g_log_capacity;

static void LogAny(uint32 kind, uint32 adr, uint32 val) {
  if (g_log_size == g_log_capacity) {
    g_log_capacity = g_log_capacity ? g_log_capacity * 2 : 1 << 18;
    g_log = realloc(g_log, g_log_capacity * sizeof(uint32));
    if (!g_log) Die("out of memory");
  }
  g_log[g_log_size++] = kind << 16 | adr << 8 | val;
}
static void Log(Ppu *ppu, uint32 kind, uint32 adr, uint32 val) {
  // With both versions run and compared, each has its own PPU: the one shown is the one recorded.
  if (ppu == g_snes->snes_ppu)
    LogAny(kind, adr, val);
}

void ppu_write(Ppu *ppu, uint8_t adr, uint8_t val) { Log(ppu, kLog_Write, adr, val); ppu_write_org(ppu, adr, val); }
uint8_t ppu_read(Ppu *ppu, uint8_t adr) { Log(ppu, kLog_Read, adr, 0); return ppu_read_org(ppu, adr); }
void ppu_runLine(Ppu *ppu, int line) { Log(ppu, kLog_Line, 0, line); ppu_runLine_org(ppu, line); }
void ppu_handleVblank(Ppu *ppu) { Log(ppu, kLog_Vblank, 0, 0); ppu_handleVblank_org(ppu); }

// ---- The sound's traffic and the save file, recorded the same way (sm_rtl.c has three functions renamed) ----
void RtlApuWrite_org(uint32 adr, uint8 val);
void RtlApuUpload_org(const uint8 *p);
void RtlWriteSram_org(void);
static bool g_rehearsal;   // the C's run of a frame that the C# then plays for good: heard and saved once only

void RtlApuWrite(uint32 adr, uint8 val) { LogAny(kLog_Apu, adr & 3, val); if (!g_rehearsal) RtlApuWrite_org(adr, val); }
void RtlApuUpload(const uint8 *p) {
  LogAny(kLog_ApuUpload, (p - g_rom) >> 16 & 0xff, (p - g_rom) >> 8 & 0xff);
  if (!g_rehearsal) RtlApuUpload_org(p);
}
void RtlWriteSram(void) { LogAny(kLog_SaveFile, 0, 0); if (!g_rehearsal) RtlWriteSram_org(); }

// ---- The game's frame in C# ----
void RunOneFrameOfGame(void);
void RtlRunFrameCompare(uint16 input, int run_what);

typedef struct State {
  Snes snes; Ppu ppu; Dma dma; Cpu cpu;
  uint8 ram[0x20000], sram[0x2000];
} State;
static State g_before, g_c, g_ours;
static void (*g_logic)(void);
static bool g_compare;
static char g_difference[1024];
static uint32 *g_c_log;
static size_t g_c_log_size, g_c_log_capacity;

static void Save(State *s) {
  s->snes = *g_snes, s->ppu = *g_snes->ppu, s->dma = *g_snes->dma, s->cpu = *g_snes->cpu;
  memcpy(s->ram, g_ram, sizeof(s->ram));
  memcpy(s->sram, g_sram, sizeof(s->sram));
}
static void Restore(const State *s) {
  *g_snes = s->snes, *g_snes->ppu = s->ppu, *g_snes->dma = s->dma, *g_snes->cpu = s->cpu;
  memcpy(g_ram, s->ram, sizeof(s->ram));
  memcpy(g_sram, s->sram, sizeof(s->sram));
}

static void CompareBytes(const char *what, const uint8 *before, const uint8 *c, const uint8 *ours, size_t size) {
  int shown = 0;
  size_t used = strlen(g_difference);
  for (size_t i = 0; i < size && shown < 8; i++)
    if (c[i] != ours[i] && used < sizeof(g_difference) - 80)
      used += snprintf(g_difference + used, sizeof(g_difference) - used, "%s %05x: C %02x, C# %02x, before %02x\n",
                       what, (int)i, c[i], ours[i], before[i]), shown++;
}

static void CompareStates(void) {
  g_difference[0] = 0;
  CompareBytes("RAM", g_before.ram, g_c.ram, g_ours.ram, sizeof(g_c.ram));
  CompareBytes("save", g_before.sram, g_c.sram, g_ours.sram, sizeof(g_c.sram));
  CompareBytes("DMA", (uint8 *)&g_before.dma, (uint8 *)&g_c.dma, (uint8 *)&g_ours.dma, sizeof(Dma));
  size_t i = 0;
  while (i < g_c_log_size && i < g_log_size && g_c_log[i] == g_log[i]) i++;
  if (i < g_c_log_size || i < g_log_size) {
    size_t used = strlen(g_difference);
    snprintf(g_difference + used, sizeof(g_difference) - used, "chip traffic (kind, register, value) %d of %d: C %06x, C# %06x\n",
             (int)i, (int)g_c_log_size, i < g_c_log_size ? g_c_log[i] : 0xffffff, i < g_log_size ? g_log[i] : 0xffffff);
  }
}

static void PlayFrame(void (*logic)(void)) {
  logic();
  DrawFrameToPpu();
}

static void RunFrame(uint16 input, int run_what) {
  if (g_runmode != 1) {
    RtlRunFrameCompare(input, run_what);
    return;
  }
  g_snes->input1->currentState = input;
  g_snes->runningWhichVersion = 0xff;
  if (g_logic && g_compare) {
    size_t start = g_log_size;
    Save(&g_before);
    g_rehearsal = true;
    PlayFrame(RunOneFrameOfGame);
    g_rehearsal = false;
    Save(&g_c);
    g_c_log_size = g_log_size - start;
    if (g_c_log_size > g_c_log_capacity) {
      g_c_log = realloc(g_c_log, (g_c_log_capacity = g_c_log_size * 2) * sizeof(uint32));
      if (!g_c_log) Die("out of memory");
    }
    memcpy(g_c_log, g_log + start, g_c_log_size * sizeof(uint32));
    if (start) Die("the log must be cleared before each compared frame");
    g_log_size = 0;
    Restore(&g_before);
  }
  PlayFrame(g_logic ? g_logic : RunOneFrameOfGame);
  if (g_logic && g_compare) {
    Save(&g_ours);
    CompareStates();
  }
  g_snes->runningWhichVersion = 0;
  // A soft reset: sm handles it only in mode 0
  if (game_state == 0xffff)
    coroutine_state_0 = 3;
}

// logic: takes the place of the C's RunOneFrameOfGame (mode 1). compare: the C plays each frame first, from the same state.
API void smref_set_logic(void (*logic)(void), int compare) { g_logic = logic; g_compare = compare; }
API const char *smref_difference(void) { return g_difference; }

// ---- What the C# game code needs from the machine ----
API const uint8 *smref_rom(void) { return g_rom; }
API uint8 *smref_sram(void) { return g_sram; }
API void smref_write_reg(int reg, int value) { WriteReg(reg, value); }
API int smref_read_reg(int reg) { return ReadReg(reg); }
API void smref_apu_write(int port, int value) { RtlApuWrite(APUI00 + port, value); }
API void smref_apu_upload(uint32 addr) { RtlApuUpload(RomPtr(addr)); }
API void smref_write_sram(void) { RtlWriteSram(); }

// ---- The C functions the C# still calls: each goes when it is ported ----
void CallCinematicFunction(uint32 ea);
uint16 CallCinematicSprInstr(uint32 ea, uint16 k, uint16 j);
void CallCinematicSprPreInstr(uint32 ea, uint16 j);
void CallCinematicSpriteObjectSetup(uint32 ea, uint16 j);
void CallCinematicSpriteInit(uint32 ea, uint16 j);
uint16 CallMode7Instr(uint32 ea, uint16 k, uint16 j);
void CallMode7PreInstr(uint32 ea, uint16 k);
void CallPalFxPreInstr(uint32 ea, uint16 k);
PairU16 CallPalInstr(uint32 ea, uint16 k, uint16 j);
void CallPalfxFunc(uint32 ea, uint16 k, uint16 j);
void CallHdmaobjPreInstr(uint32 ea, uint16 k);
const uint8 *CallHdmaobjInstr(uint32 ea, uint16 k, const uint8 *j);

// sm_82.c's kGameStateFuncs, which is static there
static Func_V_Coroutine *const kStates[45] = {
  GameState_0_Reset_Async,
  GameState_1_OpeningCinematic,
  GameState_2_GameOptionsMenu,
  GameState_3_Null,
  GameState_4_FileSelectMenus,
  GameState_5_FileSelectMap,
  InitAndLoadGameData_Async,
  GameState_7_MainGameplayFadeIn,
  GameState_8_MainGameplay,
  GameState_9_HitDoorBlock,
  GameState_10_LoadingNextRoom_Async,
  GameState_11_LoadingNextRoom_Async,
  GameState_12_Pausing_Darkening_Async,
  GameState_13_Pausing_Async,
  GameState_14_Paused_Async,
  GameState_15_Paused_Async,
  GameState_16_Unpausing_Async,
  GameState_17_Unpausing_Async,
  GameState_18_Unpausing,
  GameState_19_SamusNoHealth,
  GameState_20_SamusNoHealth_BlackOut,
  GameState_21_SamusNoHealth,
  GameState_22_SamusNoHealth_Dying,
  GameState_23_SamusNoHealth_Flashing,
  GameState_24_SamusNoHealth_Explosion,
  GameState_25_SamusNoHealth_BlackOut,
  GameState_26_GameOverMenu,
  GameState_27_ReserveTanksAuto,
  GameState_28_Unused,
  GameState_29_DebugGameOverMenu,
  GameState_37_CeresGoesBoomWithSamus,
  InitAndLoadGameData_Async,
  GameState_32_MadeItToCeresElevator,
  GameState_33_BlackoutFromCeres,
  GameState_37_CeresGoesBoomWithSamus,
  GameState_35_TimeUp,
  GameState_36_WhitingOutFromTimeUp,
  GameState_37_CeresGoesBoomWithSamus,
  GameState_38_SamusEscapesFromZebes,
  GameState_39_EndingAndCredits,
  InitAndLoadGameData_Async,
  GameState_41_TransitionToDemo,
  GameState_42_PlayingDemo_Async,
  GameState_43_TransitionFromDemo,
  GameState_44_TransitionFromDemo,
};
API int smref_c_game_state(int state) { return kStates[state](); }
API void smref_c_layer_blending(void) { LayerBlendingHandler(); }
API void smref_c_cinematic_function(uint32 ea) { CallCinematicFunction(ea); }
API int smref_c_cinematic_spr_instr(uint32 ea, int k, int j) { return CallCinematicSprInstr(ea, k, j); }
API void smref_c_cinematic_spr_pre_instr(uint32 ea, int j) { CallCinematicSprPreInstr(ea, j); }
API void smref_c_cinematic_sprite_setup(uint32 ea, int j) { CallCinematicSpriteObjectSetup(ea, j); }
API void smref_c_mode7_object_init(uint32 ea, int j) { CallCinematicSpriteInit(ea, j); }
API int smref_c_mode7_instr(uint32 ea, int k, int j) { return CallMode7Instr(ea, k, j); }
API void smref_c_mode7_pre_instr(uint32 ea, int k) { CallMode7PreInstr(ea, k); }
API void smref_c_palfx_pre_instr(uint32 ea, int k) { CallPalFxPreInstr(ea, k); }
API uint32 smref_c_palfx_instr(uint32 ea, int k, int j) { PairU16 r = CallPalInstr(ea, k, j); return r.k << 16 | r.j; }
API void smref_c_palfx_init(uint32 ea, int k, int j) { CallPalfxFunc(ea, k, j); }
API void smref_c_hdma_pre_instr(uint32 ea, int k) { CallHdmaobjPreInstr(ea, k); }
API const uint8 *smref_c_hdma_instr(uint32 ea, int k, const uint8 *j) { return CallHdmaobjInstr(ea, k, j); }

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
  RtlSetupEmuCallbacks(NULL, &RunFrame, NULL);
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
