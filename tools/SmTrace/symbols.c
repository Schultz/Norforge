// A function's name and line by its address. Apart from smtrace.c: windows.h and sm's headers share names.
#include <windows.h>
#include <dbghelp.h>
#include <stdio.h>
#include <string.h>

int FindFunction(uintptr_t at, char *name, int name_size, const char **file, int *line) {
  static int ready;
  static union { SYMBOL_INFO s; char room[sizeof(SYMBOL_INFO) + 256]; } u;
  static IMAGEHLP_LINE64 l;
  DWORD64 d;
  DWORD d2;
  HANDLE p = GetCurrentProcess();
  if (!ready) {
    SymSetOptions(SYMOPT_LOAD_LINES);
    SymInitialize(p, NULL, TRUE);
    ready = 1;
  }
  u.s.SizeOfStruct = sizeof(SYMBOL_INFO), u.s.MaxNameLen = 255;
  l.SizeOfStruct = sizeof(l);
  if (!SymFromAddr(p, at, &d, &u.s) || !SymGetLineFromAddr64(p, at, &d2, &l)) return 0;
  snprintf(name, name_size, "%s", u.s.Name);
  const char *slash = strrchr(l.FileName, '\\');
  *file = slash ? slash + 1 : l.FileName;
  *line = l.LineNumber;
  return 1;
}
