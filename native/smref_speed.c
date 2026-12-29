// How Ridley and the baby Metroid fly to a point, as the original does it: see Norforge's EnemySpeed.cs. For sm's own
// functions, that build.ps1 gives other names.
#include "src/ida_types.h"
#include "src/variables.h"
#include "src/sm_rtl.h"
#include "src/funcs.h"
#include "src/enemy_types.h"

static void Towards(uint16 *speed, uint16 at, uint16 to, uint16 slowness, int most, int brake) {
  int16 off = at - to;
  if (off == 0)
    return;
  int up = off < 0, carry = at >= to, times = 1;
  uint16 step = SnesDivide(up ? -off : off, slowness), now = *speed;
  if (step == 0)
    step = 1;
  if (up == ((int16)now < 0)) {
    times = 3;
    if (brake >= 0) {
      times = 2;
      now = up ? now + brake : now - brake;
      carry = up ? now + 8 > 0xffff : now >= 8;
      now = up ? now + 8 : now - 8;
    }
  }
  for (; times > 0; times--) {
    uint32 sum = now + (up ? step : (uint16)~step) + carry;
    carry = sum > 0xffff;
    now = sum;
  }
  if (up ? !sign16(now - most) : sign16(now + most))
    now = up ? most : -most;
  *speed = now;
}

void Ridley_Func_105(uint16 k, uint16 r18, uint16 r24, uint16 r26) {
  Enemy_Ridley *E = Get_Ridley(k);
  Towards(&E->ridley_var_B, E->base.x_pos, r18, r24, 0x500, r26);
}

void Ridley_Func_104(uint16 k, uint16 j, uint16 a, uint16 r18, uint16 r20) {
  Enemy_Ridley *E = Get_Ridley(k);
  Ridley_Func_105(k, r18, 16 - j, a);
  Towards(&E->ridley_var_C, E->base.y_pos, r20, 16 - j, 0x500, a);
}

void Ridley_Func_107(uint16 k, uint16 r18, uint16 r24) {
  Enemy_Ridley *E = Get_Ridley(k);
  Towards(&E->ridley_var_B, E->base.x_pos, r18, r24, 0x500, -1);
}

void Ridley_Func_106(uint16 k, uint16 j, uint16 r18, uint16 r20) {
  Enemy_Ridley *E = Get_Ridley(k);
  Ridley_Func_107(k, r18, 16 - j);
  Towards(&E->ridley_var_C, E->base.y_pos, r20, 16 - j, 0x500, -1);
}

void Shitroid_GraduallyAccelerateHoriz(uint16 k, uint16 r18, uint16 r24, uint16 r26) {
  Enemy_Shitroid *E = Get_Shitroid(k);
  int brake = 0;
  if (Shitroid_CheckIfOnScreen(k) & 1)
    brake = (int16)(E->base.x_pos - r18) < 0 ? r26 + 1 : r26;
  Towards(&E->shitr_var_B, E->base.x_pos, r18, r24, 0x800, brake);
}

void Shitroid_GraduallyAccelerateTowardsPt(uint16 k, uint16 j, uint16 r18, uint16 r20, uint16 r26) {
  Enemy_Shitroid *E = Get_Shitroid(k);
  Shitroid_GraduallyAccelerateHoriz(k, r18, 16 - j, r26);
  Towards(&E->shitr_var_C, E->base.y_pos, r20, 16 - j, 0x500, 0);
}
