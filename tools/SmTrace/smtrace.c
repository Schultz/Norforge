// Which of sm's functions run, in which game states: what there is to port for a part of the game.
//   smtrace <rom> <frames> [frame:buttons]...     buttons (hex, SNES order from bit 0: B Y Select Start ...) held from a frame on
// Prints: file:line function, its first frame, calls, and the game states it ran in.
#include "../../native/smref_api.c"
int FindFunction(uintptr_t at, char *name, int name_size, const char **file, int *line);   // symbols.c

enum { kSlots = 1 << 15 };
static struct { uintptr_t at; int first, calls; uint64 states; } g_seen[kSlots];
static int g_frame, g_on;

void Entered(uintptr_t at) {
  if (!g_on) return;
  uint32 i = (uint32)(at * 2654435761u) >> 17;
  while (g_seen[i].at && g_seen[i].at != at) i = (i + 1) & (kSlots - 1);
  if (!g_seen[i].at) g_seen[i].at = at, g_seen[i].first = g_frame;
  g_seen[i].calls++;
  g_seen[i].states |= 1ull << (game_state & 63);
}

int main(int argc, char **argv) {
  if (argc < 3) { fprintf(stderr, "smtrace <rom> <frames> [frame:buttons]...\n"); return 2; }
  if (smref_init(argv[1], 1)) return 1;
  int buttons = 0, frames = atoi(argv[2]);
  for (g_frame = 0; g_frame < frames; g_frame++) {
    for (int i = 3; i < argc; i++) {
      int at, held;
      if (sscanf(argv[i], "%d:%x", &at, &held) == 2 && at == g_frame) buttons = held;
    }
    g_on = 1;
    smref_run_frame(buttons);
    g_on = 0;
    smref_log_clear();
  }
  for (int i = 0; i < kSlots; i++) {
    if (!g_seen[i].at) continue;
    char name[256];
    const char *file;
    int line;
    if (!FindFunction(g_seen[i].at, name, sizeof(name), &file, &line)) continue;
    printf("%s:%d %s first=%d calls=%d states=", file, line, name, g_seen[i].first, g_seen[i].calls);
    for (int s = 0; s < 64; s++) if (g_seen[i].states >> s & 1) printf("%d,", s);
    printf("\n");
  }
  return 0;
}
