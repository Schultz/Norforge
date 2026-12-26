// Included before all of sm's files: what sm prints to find its own faults is not wanted while SmDiff calls single functions.
#include <stdio.h>
extern int g_quiet;
#define printf(...) ((void)(g_quiet || printf(__VA_ARGS__)))
