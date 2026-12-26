// Where the C is, for tools/SmDiff: when a frame does not end, or crashes. Apart from smref_api.c: windows.h and sm
// have names in common.
#include <stdbool.h>
#include <stdio.h>
#include <malloc.h>
#include <windows.h>
#include <dbghelp.h>
#pragma comment(lib, "dbghelp.lib")
int WatchedGameState(void);
int WatchedRoom(void);
void WatchedPlms(void);
static HANDLE g_game_thread;
static char g_where[2048];

// The stack as it was, for one that goes on
static char *g_stack;
static DWORD64 g_stack_at, g_stack_size;
static BOOL CALLBACK ReadStack(HANDLE process, DWORD64 at, void *to, DWORD size, DWORD *done) {
  if (g_stack && at >= g_stack_at && at + size <= g_stack_at + g_stack_size) {
    memcpy(to, g_stack + (at - g_stack_at), size);
    *done = size;
    return TRUE;
  }
  SIZE_T n = 0;
  BOOL ok = ReadProcessMemory(process, (void *)at, to, size, &n);
  *done = (DWORD)n;
  return ok;
}

static void Where(CONTEXT context) {
  static bool ready;
  HANDLE process = GetCurrentProcess();
  if (!ready) SymInitialize(process, NULL, TRUE), ready = true;
  STACKFRAME64 f = { 0 };
  f.AddrPC.Offset = context.Rip, f.AddrFrame.Offset = context.Rbp, f.AddrStack.Offset = context.Rsp;
  f.AddrPC.Mode = f.AddrFrame.Mode = f.AddrStack.Mode = AddrModeFlat;
  size_t used = 0;
  g_where[0] = 0;
  for (int i = 0; i < 12 && StackWalk64(IMAGE_FILE_MACHINE_AMD64, process, g_game_thread, &f, &context, ReadStack,
                                        SymFunctionTableAccess64, SymGetModuleBase64, NULL); i++) {
    char room[sizeof(SYMBOL_INFO) + 256] = { 0 };
    SYMBOL_INFO *symbol = (SYMBOL_INFO *)room;
    symbol->SizeOfStruct = sizeof(SYMBOL_INFO), symbol->MaxNameLen = 255;
    IMAGEHLP_LINE64 line = { sizeof(line) };
    DWORD64 at; DWORD column;
    bool named = SymFromAddr(process, f.AddrPC.Offset, &at, symbol);
    if (!SymGetLineFromAddr64(process, f.AddrPC.Offset, &column, &line)) line.LineNumber = 0;
    if (used < sizeof(g_where) - 300)
      used += snprintf(g_where + used, sizeof(g_where) - used, "%s:%d < ", named ? symbol->Name : "?", (int)line.LineNumber);
  }
}
// From another thread
__declspec(dllexport) const char *smref_where(void) {
  CONTEXT context = { .ContextFlags = CONTEXT_FULL };
  // Only the registers and the stack are taken while it is stopped: it may hold a lock that the rest needs
  static char stack[1 << 16];
  SuspendThread(g_game_thread);
  bool got = GetThreadContext(g_game_thread, &context);
  if (got) {
    MEMORY_BASIC_INFORMATION m;
    VirtualQuery((void *)context.Rsp, &m, sizeof(m));
    size_t size = (char *)m.BaseAddress + m.RegionSize - (char *)context.Rsp;
    memcpy(stack, (void *)context.Rsp, g_stack_size = size < sizeof(stack) ? size : sizeof(stack));
    g_stack = stack, g_stack_at = context.Rsp;
  }
  ResumeThread(g_game_thread);
  if (got) Where(context);
  g_stack = NULL;
  return g_where;
}
// ---- A call that may crash or never end ----
enum { kStopped = 0xE0000001 };
static volatile bool g_no_end;
static volatile LONG64 g_call_began;
static bool g_calls;
static HMODULE g_module;
void StopCall(void) { if (g_call_began) RaiseException(kStopped, 0, 0, NULL); }

// Makes a call that goes on for long crash, as if it called address 0: only while it is in sm's own code, where that breaks nothing
static DWORD WINAPI EndCalls(void *unused) {
  for (LONG64 last = 0;; Sleep(g_call_began && g_call_began == last ? 1 : 15)) {
    LONG64 began = g_call_began;
    if (began && began == last) {
      CONTEXT context = { .ContextFlags = CONTEXT_FULL };
      HMODULE at = NULL;
      SuspendThread(g_game_thread);
      if (g_call_began == began && GetThreadContext(g_game_thread, &context)
          && GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (char *)context.Rip, &at) && at == g_module) {
        context.Rsp -= 8;
        *(DWORD64 *)context.Rsp = context.Rip;
        context.Rip = 0;
        g_no_end = true;
        SetThreadContext(g_game_thread, &context);
      }
      ResumeThread(g_game_thread);
    }
    last = began;
  }
}
// The library's variables
char *ModuleData(size_t *size) {
  static const char here;
  HMODULE module;
  GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, &here, &module);
  IMAGE_NT_HEADERS *headers = (IMAGE_NT_HEADERS *)((char *)module + ((IMAGE_DOS_HEADER *)module)->e_lfanew);
  IMAGE_SECTION_HEADER *section = IMAGE_FIRST_SECTION(headers);
  while (strcmp((char *)section->Name, ".data")) section++;
  *size = section->Misc.VirtualSize;
  return (char *)module + section->VirtualAddress;
}
// Before anything is kept, or it would be forgotten
void ReadyForCalls(void) {
  if (!g_calls) {
    g_calls = true;
    DuplicateHandle(GetCurrentProcess(), GetCurrentThread(), GetCurrentProcess(), &g_game_thread, 0, FALSE, DUPLICATE_SAME_ACCESS);
    GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (char *)&StopCall, &g_module);
    CreateThread(NULL, 0, EndCalls, NULL, 0, NULL);
  }
}
int GuardedCall(unsigned long long (*f)(unsigned long long *), unsigned long long *a, unsigned long long *result) {
  LARGE_INTEGER now;
  int how = 0;
  __try {
    QueryPerformanceCounter(&now);
    g_no_end = false;
    g_call_began = now.QuadPart;
    *result = f(a);
    g_call_began = 0;
  } __except (EXCEPTION_EXECUTE_HANDLER) {
    how = g_no_end ? 2 : 1;
    if (GetExceptionCode() == EXCEPTION_STACK_OVERFLOW) _resetstkoflw();
    g_call_began = 0;
  }
  return how;
}

static LONG CALLBACK OnException(EXCEPTION_POINTERS *e) {
  if (g_call_began) return EXCEPTION_CONTINUE_SEARCH;
  HMODULE at, ours;
  DWORD how = GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT;
  if (e->ExceptionRecord->ExceptionCode == EXCEPTION_ACCESS_VIOLATION
      && GetModuleHandleExA(how, (char *)e->ExceptionRecord->ExceptionAddress, &at) && GetModuleHandleExA(how, (char *)&Where, &ours) && at == ours) {
    Where(*e->ContextRecord);
    printf("CRASH in the C: game state %d, room %04x: %s\n", WatchedGameState(), WatchedRoom(), g_where);
    WatchedPlms();
    fflush(stdout);
    ExitProcess(3);
  }
  return EXCEPTION_CONTINUE_SEARCH;
}
__declspec(dllexport) void smref_watch(void) {
  DuplicateHandle(GetCurrentProcess(), GetCurrentThread(), GetCurrentProcess(), &g_game_thread, 0, FALSE, DUPLICATE_SAME_ACCESS);
  AddVectoredExceptionHandler(1, OnException);
}
