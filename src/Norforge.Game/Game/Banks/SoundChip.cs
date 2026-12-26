// Translated from sm (MIT, see THIRD-PARTY-NOTICES.txt) by tools/Translate.
#pragma warning disable CS0162, CS0219, CS0675   // code never reached, variables never read: as in sm
using static Norforge.SuperMetroid.Const;
using static Norforge.SuperMetroid.Ram;
using static Norforge.SuperMetroid.Reg;
using static Norforge.SuperMetroid.Rtl;

namespace Norforge.SuperMetroid;

public static unsafe partial class SoundPlayer
{
    private static readonly ConstTable<int> rateValues = Table<int>([
        0, 2048, 1536, 1280, 1024, 768, 640, 512, 384, 320, 256, 192, 160, 128, 96, 80, 64, 48, 40, 32, 24, 20, 16,
        12, 10, 8, 6, 5, 4, 3, 2, 1,
    ]);
    private static readonly ConstTable<ushort> gaussValues = Table<ushort>([
        0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000,
        0x000, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x002, 0x002, 0x002,
        0x002, 0x002, 0x002, 0x002, 0x003, 0x003, 0x003, 0x003, 0x003, 0x004, 0x004, 0x004, 0x004, 0x004, 0x005,
        0x005, 0x005, 0x005, 0x006, 0x006, 0x006, 0x006, 0x007, 0x007, 0x007, 0x008, 0x008, 0x008, 0x009, 0x009,
        0x009, 0x00A, 0x00A, 0x00A, 0x00B, 0x00B, 0x00B, 0x00C, 0x00C, 0x00D, 0x00D, 0x00E, 0x00E, 0x00F, 0x00F,
        0x00F, 0x010, 0x010, 0x011, 0x011, 0x012, 0x013, 0x013, 0x014, 0x014, 0x015, 0x015, 0x016, 0x017, 0x017,
        0x018, 0x018, 0x019, 0x01A, 0x01B, 0x01B, 0x01C, 0x01D, 0x01D, 0x01E, 0x01F, 0x020, 0x020, 0x021, 0x022,
        0x023, 0x024, 0x024, 0x025, 0x026, 0x027, 0x028, 0x029, 0x02A, 0x02B, 0x02C, 0x02D, 0x02E, 0x02F, 0x030,
        0x031, 0x032, 0x033, 0x034, 0x035, 0x036, 0x037, 0x038, 0x03A, 0x03B, 0x03C, 0x03D, 0x03E, 0x040, 0x041,
        0x042, 0x043, 0x045, 0x046, 0x047, 0x049, 0x04A, 0x04C, 0x04D, 0x04E, 0x050, 0x051, 0x053, 0x054, 0x056,
        0x057, 0x059, 0x05A, 0x05C, 0x05E, 0x05F, 0x061, 0x063, 0x064, 0x066, 0x068, 0x06A, 0x06B, 0x06D, 0x06F,
        0x071, 0x073, 0x075, 0x076, 0x078, 0x07A, 0x07C, 0x07E, 0x080, 0x082, 0x084, 0x086, 0x089, 0x08B, 0x08D,
        0x08F, 0x091, 0x093, 0x096, 0x098, 0x09A, 0x09C, 0x09F, 0x0A1, 0x0A3, 0x0A6, 0x0A8, 0x0AB, 0x0AD, 0x0AF,
        0x0B2, 0x0B4, 0x0B7, 0x0BA, 0x0BC, 0x0BF, 0x0C1, 0x0C4, 0x0C7, 0x0C9, 0x0CC, 0x0CF, 0x0D2, 0x0D4, 0x0D7,
        0x0DA, 0x0DD, 0x0E0, 0x0E3, 0x0E6, 0x0E9, 0x0EC, 0x0EF, 0x0F2, 0x0F5, 0x0F8, 0x0FB, 0x0FE, 0x101, 0x104,
        0x107, 0x10B, 0x10E, 0x111, 0x114, 0x118, 0x11B, 0x11E, 0x122, 0x125, 0x129, 0x12C, 0x130, 0x133, 0x137,
        0x13A, 0x13E, 0x141, 0x145, 0x148, 0x14C, 0x150, 0x153, 0x157, 0x15B, 0x15F, 0x162, 0x166, 0x16A, 0x16E,
        0x172, 0x176, 0x17A, 0x17D, 0x181, 0x185, 0x189, 0x18D, 0x191, 0x195, 0x19A, 0x19E, 0x1A2, 0x1A6, 0x1AA,
        0x1AE, 0x1B2, 0x1B7, 0x1BB, 0x1BF, 0x1C3, 0x1C8, 0x1CC, 0x1D0, 0x1D5, 0x1D9, 0x1DD, 0x1E2, 0x1E6, 0x1EB,
        0x1EF, 0x1F3, 0x1F8, 0x1FC, 0x201, 0x205, 0x20A, 0x20F, 0x213, 0x218, 0x21C, 0x221, 0x226, 0x22A, 0x22F,
        0x233, 0x238, 0x23D, 0x241, 0x246, 0x24B, 0x250, 0x254, 0x259, 0x25E, 0x263, 0x267, 0x26C, 0x271, 0x276,
        0x27B, 0x280, 0x284, 0x289, 0x28E, 0x293, 0x298, 0x29D, 0x2A2, 0x2A6, 0x2AB, 0x2B0, 0x2B5, 0x2BA, 0x2BF,
        0x2C4, 0x2C9, 0x2CE, 0x2D3, 0x2D8, 0x2DC, 0x2E1, 0x2E6, 0x2EB, 0x2F0, 0x2F5, 0x2FA, 0x2FF, 0x304, 0x309,
        0x30E, 0x313, 0x318, 0x31D, 0x322, 0x326, 0x32B, 0x330, 0x335, 0x33A, 0x33F, 0x344, 0x349, 0x34E, 0x353,
        0x357, 0x35C, 0x361, 0x366, 0x36B, 0x370, 0x374, 0x379, 0x37E, 0x383, 0x388, 0x38C, 0x391, 0x396, 0x39B,
        0x39F, 0x3A4, 0x3A9, 0x3AD, 0x3B2, 0x3B7, 0x3BB, 0x3C0, 0x3C5, 0x3C9, 0x3CE, 0x3D2, 0x3D7, 0x3DC, 0x3E0,
        0x3E5, 0x3E9, 0x3ED, 0x3F2, 0x3F6, 0x3FB, 0x3FF, 0x403, 0x408, 0x40C, 0x410, 0x415, 0x419, 0x41D, 0x421,
        0x425, 0x42A, 0x42E, 0x432, 0x436, 0x43A, 0x43E, 0x442, 0x446, 0x44A, 0x44E, 0x452, 0x455, 0x459, 0x45D,
        0x461, 0x465, 0x468, 0x46C, 0x470, 0x473, 0x477, 0x47A, 0x47E, 0x481, 0x485, 0x488, 0x48C, 0x48F, 0x492,
        0x496, 0x499, 0x49C, 0x49F, 0x4A2, 0x4A6, 0x4A9, 0x4AC, 0x4AF, 0x4B2, 0x4B5, 0x4B7, 0x4BA, 0x4BD, 0x4C0,
        0x4C3, 0x4C5, 0x4C8, 0x4CB, 0x4CD, 0x4D0, 0x4D2, 0x4D5, 0x4D7, 0x4D9, 0x4DC, 0x4DE, 0x4E0, 0x4E3, 0x4E5,
        0x4E7, 0x4E9, 0x4EB, 0x4ED, 0x4EF, 0x4F1, 0x4F3, 0x4F5, 0x4F6, 0x4F8, 0x4FA, 0x4FB, 0x4FD, 0x4FF, 0x500,
        0x502, 0x503, 0x504, 0x506, 0x507, 0x508, 0x50A, 0x50B, 0x50C, 0x50D, 0x50E, 0x50F, 0x510, 0x511, 0x511,
        0x512, 0x513, 0x514, 0x514, 0x515, 0x516, 0x516, 0x517, 0x517, 0x517, 0x518, 0x518, 0x518, 0x518, 0x518,
        0x519, 0x519,
    ]);

    public static void dsp_reset(Dsp* dsp)
    {
        Fill(dsp->ram, 0, 128);
        dsp->ram[0x7c] = 0xff;
        for (int i = 0; i < 8; i++)
        {
            dsp->channel[i].pitch = 0;
            dsp->channel[i].pitchCounter = 0;
            dsp->channel[i].pitchModulation = false;
            Fill(dsp->channel[i].decodeBuffer, 0, 38);
            dsp->channel[i].srcn = 0;
            dsp->channel[i].decodeOffset = 0;
            dsp->channel[i].previousFlags = 0;
            dsp->channel[i].old = 0;
            dsp->channel[i].older = 0;
            dsp->channel[i].useNoise = false;
            Fill(dsp->channel[i].adsrRates, 0, 8);
            dsp->channel[i].rateCounter = 0;
            dsp->channel[i].adsrState = 0;
            dsp->channel[i].sustainLevel = 0;
            dsp->channel[i].useGain = false;
            dsp->channel[i].gainMode = 0;
            dsp->channel[i].directGain = false;
            dsp->channel[i].gainValue = 0;
            dsp->channel[i].gain = 0;
            dsp->channel[i].keyOn = false;
            dsp->channel[i].keyOff = false;
            dsp->channel[i].sampleOut = 0;
            dsp->channel[i].volumeL = 0;
            dsp->channel[i].volumeR = 0;
            dsp->channel[i].echoEnable = false;
        }
        dsp->dirPage = 0;
        dsp->evenCycle = false;
        dsp->mute = true;
        dsp->reset = true;
        dsp->masterVolumeL = 0;
        dsp->masterVolumeR = 0;
        dsp->noiseSample = -0x4000;
        dsp->noiseRate = 0;
        dsp->noiseCounter = 0;
        dsp->echoWrites = false;
        dsp->echoVolumeL = 0;
        dsp->echoVolumeR = 0;
        dsp->feedbackVolume = 0;
        dsp->echoBufferAdr = 0;
        dsp->echoDelay = 1;
        dsp->echoRemain = 1;
        dsp->echoBufferIndex = 0;
        dsp->firBufferIndex = 0;
        Fill(dsp->firValues, 0, 8);
        Fill(dsp->firBufferL, 0, 16);
        Fill(dsp->firBufferR, 0, 16);
        Fill(dsp->sampleBuffer, 0, 2136);
        dsp->sampleOffset = 0;
    }

    public static void dsp_cycle(Dsp* dsp)
    {
        int totalL = 0;
        int totalR = 0;
        for (int i = 0; i < 8; i++)
        {
            dsp_cycleChannel(dsp, i);
            totalL += dsp->channel[i].sampleOut * dsp->channel[i].volumeL >> 6;
            totalR += dsp->channel[i].sampleOut * dsp->channel[i].volumeR >> 6;
            totalL = totalL < -0x8000 ? -0x8000 : totalL > 0x7fff ? 0x7fff : totalL;
            totalR = totalR < -0x8000 ? -0x8000 : totalR > 0x7fff ? 0x7fff : totalR;
        }
        totalL = totalL * dsp->masterVolumeL >> 7;
        totalR = totalR * dsp->masterVolumeR >> 7;
        totalL = totalL < -0x8000 ? -0x8000 : totalL > 0x7fff ? 0x7fff : totalL;
        totalR = totalR < -0x8000 ? -0x8000 : totalR > 0x7fff ? 0x7fff : totalR;
        dsp_handleEcho(dsp, &totalL, &totalR);
        if (dsp->mute)
        {
            totalL = 0;
            totalR = 0;
        }
        dsp_handleNoise(dsp);
        if (dsp->sampleOffset < 534)
        {
            dsp->sampleBuffer[dsp->sampleOffset * 2] = (short)totalL;
            dsp->sampleBuffer[dsp->sampleOffset * 2 + 1] = (short)totalR;
            dsp->sampleOffset++;
        }
        dsp->evenCycle = !dsp->evenCycle;
    }

    public static void dsp_handleEcho(Dsp* dsp, int* outputL, int* outputR)
    {
        ushort adr = (ushort)(dsp->echoBufferAdr + dsp->echoBufferIndex * 4);
        dsp->firBufferL[dsp->firBufferIndex] = (short)(dsp->apu_ram[adr] + (dsp->apu_ram[adr + 1 & 0xffff] << 8));
        dsp->firBufferL[dsp->firBufferIndex] >>= 1;
        dsp->firBufferR[dsp->firBufferIndex] = (short)(dsp->apu_ram[adr + 2 & 0xffff] + (dsp->apu_ram[adr + 3 & 0xffff] << 8));
        dsp->firBufferR[dsp->firBufferIndex] >>= 1;
        int sumL = 0;
        int sumR = 0;
        for (int i = 0; i < 8; i++)
        {
            sumL += dsp->firBufferL[dsp->firBufferIndex + i + 1 & 0x7] * dsp->firValues[i] >> 6;
            sumR += dsp->firBufferR[dsp->firBufferIndex + i + 1 & 0x7] * dsp->firValues[i] >> 6;
            if (i == 6)
            {
                sumL = (short)(sumL & 0xffff);
                sumR = (short)(sumR & 0xffff);
            }
        }
        sumL = sumL < -0x8000 ? -0x8000 : sumL > 0x7fff ? 0x7fff : sumL;
        sumR = sumR < -0x8000 ? -0x8000 : sumR > 0x7fff ? 0x7fff : sumR;
        int outL = *outputL + (sumL * dsp->echoVolumeL >> 7);
        int outR = *outputR + (sumR * dsp->echoVolumeR >> 7);
        *outputL = outL < -0x8000 ? -0x8000 : outL > 0x7fff ? 0x7fff : outL;
        *outputR = outR < -0x8000 ? -0x8000 : outR > 0x7fff ? 0x7fff : outR;
        int inL = 0;
        int inR = 0;
        for (int i = 0; i < 8; i++)
            if (dsp->channel[i].echoEnable)
            {
                inL += dsp->channel[i].sampleOut * dsp->channel[i].volumeL >> 6;
                inR += dsp->channel[i].sampleOut * dsp->channel[i].volumeR >> 6;
                inL = inL < -0x8000 ? -0x8000 : inL > 0x7fff ? 0x7fff : inL;
                inR = inR < -0x8000 ? -0x8000 : inR > 0x7fff ? 0x7fff : inR;
            }
        inL += sumL * dsp->feedbackVolume >> 7;
        inR += sumR * dsp->feedbackVolume >> 7;
        inL = inL < -0x8000 ? -0x8000 : inL > 0x7fff ? 0x7fff : inL;
        inR = inR < -0x8000 ? -0x8000 : inR > 0x7fff ? 0x7fff : inR;
        inL &= 0xfffe;
        inR &= 0xfffe;
        if (dsp->echoWrites)
        {
            dsp->apu_ram[adr] = (byte)(inL & 0xff);
            dsp->apu_ram[adr + 1 & 0xffff] = (byte)(inL >> 8);
            dsp->apu_ram[adr + 2 & 0xffff] = (byte)(inR & 0xff);
            dsp->apu_ram[adr + 3 & 0xffff] = (byte)(inR >> 8);
        }
        dsp->firBufferIndex++;
        dsp->firBufferIndex &= 7;
        dsp->echoBufferIndex++;
        dsp->echoRemain--;
        if (dsp->echoRemain == 0)
        {
            dsp->echoRemain = dsp->echoDelay;
            dsp->echoBufferIndex = 0;
        }
    }

    public static void dsp_cycleChannel(Dsp* dsp, int ch)
    {
        ushort pitch = dsp->channel[ch].pitch;
        if (ch > 0 && dsp->channel[ch].pitchModulation)
        {
            int factor = (dsp->channel[ch - 1].sampleOut >> 4) + 0x400;
            pitch = (ushort)(pitch * factor >> 10);
            if (pitch > 0x3fff)
                pitch = 0x3fff;
        }
        int newCounter = dsp->channel[ch].pitchCounter + pitch;
        if (newCounter > 0xffff)
            dsp_decodeBrr(dsp, ch);
        dsp->channel[ch].pitchCounter = (ushort)newCounter;
        short sample = 0;
        if (dsp->channel[ch].useNoise)
            sample = dsp->noiseSample;
        else
            sample = dsp_getSample(dsp, ch, dsp->channel[ch].pitchCounter >> 12, dsp->channel[ch].pitchCounter >> 4 & 0xff);
        if (dsp->reset)
        {
            dsp->channel[ch].adsrState = 4;
            dsp->channel[ch].gain = 0;
        }
        bool doingDirectGain = dsp->channel[ch].adsrState != 4 && dsp->channel[ch].useGain && dsp->channel[ch].directGain;
        ushort rate = (ushort)(dsp->channel[ch].adsrState == 4 ? 0 : dsp->channel[ch].adsrRates[dsp->channel[ch].adsrState]);
        if (dsp->channel[ch].adsrState != 4 && !doingDirectGain && rate != 0)
            dsp->channel[ch].rateCounter++;
        if (dsp->channel[ch].adsrState == 4 || !doingDirectGain && dsp->channel[ch].rateCounter >= rate && rate != 0)
        {
            if (dsp->channel[ch].adsrState != 4)
                dsp->channel[ch].rateCounter = 0;
            dsp_handleGain(dsp, ch);
        }
        if (doingDirectGain)
            dsp->channel[ch].gain = dsp->channel[ch].gainValue;
        dsp->ram[ch << 4 | 8] = (byte)(dsp->channel[ch].gain >> 4);
        sample = (short)(sample * dsp->channel[ch].gain >> 11);
        dsp->ram[ch << 4 | 9] = (byte)(sample >> 7);
        dsp->channel[ch].sampleOut = sample;
    }

    public static void dsp_handleGain(Dsp* dsp, int ch)
    {
        switch (dsp->channel[ch].adsrState)
        {
            case 0:
            {
                ushort rate = dsp->channel[ch].adsrRates[dsp->channel[ch].adsrState];
                dsp->channel[ch].gain += (ushort)(rate == 1 ? 1024 : 32);
                if (dsp->channel[ch].gain >= 0x7e0)
                    dsp->channel[ch].adsrState = 1;
                if (dsp->channel[ch].gain > 0x7ff)
                    dsp->channel[ch].gain = 0x7ff;
                break;
            }
            case 1:
                dsp->channel[ch].gain -= (ushort)((dsp->channel[ch].gain - 1 >> 8) + 1);
                if (dsp->channel[ch].gain < dsp->channel[ch].sustainLevel)
                    dsp->channel[ch].adsrState = 2;
                break;
            case 2: dsp->channel[ch].gain -= (ushort)((dsp->channel[ch].gain - 1 >> 8) + 1); break;
            case 3:
                switch (dsp->channel[ch].gainMode)
                {
                    case 0:
                        dsp->channel[ch].gain -= 32;
                        if (dsp->channel[ch].gain > 0x7ff)
                            dsp->channel[ch].gain = 0;
                        break;
                    case 1: dsp->channel[ch].gain -= (ushort)((dsp->channel[ch].gain - 1 >> 8) + 1); break;
                    case 2:
                        dsp->channel[ch].gain += 32;
                        if (dsp->channel[ch].gain > 0x7ff)
                            dsp->channel[ch].gain = 0x7ff;
                        break;
                    case 3:
                        dsp->channel[ch].gain += (ushort)(dsp->channel[ch].gain < 0x600 ? 32 : 8);
                        if (dsp->channel[ch].gain > 0x7ff)
                            dsp->channel[ch].gain = 0x7ff;
                        break;
                }
                break;
            case 4:
                dsp->channel[ch].gain -= 8;
                if (dsp->channel[ch].gain > 0x7ff)
                    dsp->channel[ch].gain = 0;
                break;
        }
    }

    public static short dsp_getSample(Dsp* dsp, int ch, int sampleNum, int offset)
    {
        short news = dsp->channel[ch].decodeBuffer[sampleNum + 3];
        short olds = dsp->channel[ch].decodeBuffer[sampleNum + 2];
        short olders = dsp->channel[ch].decodeBuffer[sampleNum + 1];
        short oldests = dsp->channel[ch].decodeBuffer[sampleNum];
        int @out = gaussValues[0xff - offset] * oldests >> 10;
        @out += gaussValues[0x1ff - offset] * olders >> 10;
        @out += gaussValues[0x100 + offset] * olds >> 10;
        @out = (short)(@out & 0xffff);
        @out += gaussValues[offset] * news >> 10;
        @out = @out < -0x8000 ? -0x8000 : @out > 0x7fff ? 0x7fff : @out;
        return (short)(@out >> 1);
    }

    public static void dsp_decodeBrr(Dsp* dsp, int ch)
    {
        dsp->channel[ch].decodeBuffer[0] = dsp->channel[ch].decodeBuffer[16];
        dsp->channel[ch].decodeBuffer[1] = dsp->channel[ch].decodeBuffer[17];
        dsp->channel[ch].decodeBuffer[2] = dsp->channel[ch].decodeBuffer[18];
        if (dsp->channel[ch].previousFlags == 1 || dsp->channel[ch].previousFlags == 3)
        {
            ushort samplePointer = (ushort)(dsp->dirPage + 4 * dsp->channel[ch].srcn);
            dsp->channel[ch].decodeOffset = dsp->apu_ram[samplePointer + 2 & 0xffff];
            dsp->channel[ch].decodeOffset |= (ushort)(dsp->apu_ram[samplePointer + 3 & 0xffff] << 8);
            if (dsp->channel[ch].previousFlags == 1)
            {
                dsp->channel[ch].adsrState = 4;
                dsp->channel[ch].gain = 0;
            }
            dsp->ram[0x7c] |= (byte)(1 << ch);
        }
        byte header = dsp->apu_ram[dsp->channel[ch].decodeOffset++];
        int shift = header >> 4;
        int filter = (header & 0xc) >> 2;
        dsp->channel[ch].previousFlags = (byte)(header & 0x3);
        byte curByte = 0;
        int old = dsp->channel[ch].old;
        int older = dsp->channel[ch].older;
        for (int i = 0; i < 16; i++)
        {
            int s = 0;
            if ((i & 1) != 0)
                s = curByte & 0xf;
            else
            {
                curByte = dsp->apu_ram[dsp->channel[ch].decodeOffset++];
                s = curByte >> 4;
            }
            if (s > 7)
                s -= 16;
            if (shift <= 0xc)
                s = s << shift >> 1;
            else
                s = s >> 3 << 12;
            switch (filter)
            {
                case 1: s += old + (-old >> 4); break;
                case 2: s += 2 * old + (3 * -old >> 5) - older + (older >> 4); break;
                case 3: s += 2 * old + (13 * -old >> 6) - older + (3 * older >> 4); break;
            }
            s = s < -0x8000 ? -0x8000 : s > 0x7fff ? 0x7fff : s;
            s = (short)((s & 0x7fff) << 1) >> 1;
            older = old;
            old = s;
            dsp->channel[ch].decodeBuffer[i + 3] = (short)s;
        }
        dsp->channel[ch].older = (short)older;
        dsp->channel[ch].old = (short)old;
    }

    public static void dsp_handleNoise(Dsp* dsp)
    {
        if (dsp->noiseRate != 0)
            dsp->noiseCounter++;
        if (dsp->noiseCounter >= dsp->noiseRate && dsp->noiseRate != 0)
        {
            int bit = dsp->noiseSample & 1 ^ dsp->noiseSample >> 1 & 1;
            dsp->noiseSample = (short)(dsp->noiseSample >> 1 & 0x3fff | bit << 14);
            dsp->noiseSample = (short)((short)((dsp->noiseSample & 0x7fff) << 1) >> 1);
            dsp->noiseCounter = 0;
        }
    }

    public static void dsp_write(Dsp* dsp, byte adr, byte val)
    {
        int ch = adr >> 4;
        switch (adr)
        {
            case 0x00:
            case 0x10:
            case 0x20:
            case 0x30:
            case 0x40:
            case 0x50:
            case 0x60:
            case 0x70: dsp->channel[ch].volumeL = (sbyte)val; break;
            case 0x01:
            case 0x11:
            case 0x21:
            case 0x31:
            case 0x41:
            case 0x51:
            case 0x61:
            case 0x71: dsp->channel[ch].volumeR = (sbyte)val; break;
            case 0x02:
            case 0x12:
            case 0x22:
            case 0x32:
            case 0x42:
            case 0x52:
            case 0x62:
            case 0x72: dsp->channel[ch].pitch = (ushort)(dsp->channel[ch].pitch & 0x3f00 | val); break;
            case 0x03:
            case 0x13:
            case 0x23:
            case 0x33:
            case 0x43:
            case 0x53:
            case 0x63:
            case 0x73: dsp->channel[ch].pitch = (ushort)((dsp->channel[ch].pitch & 0x00ff | val << 8) & 0x3fff); break;
            case 0x04:
            case 0x14:
            case 0x24:
            case 0x34:
            case 0x44:
            case 0x54:
            case 0x64:
            case 0x74: dsp->channel[ch].srcn = val; break;
            case 0x05:
            case 0x15:
            case 0x25:
            case 0x35:
            case 0x45:
            case 0x55:
            case 0x65:
            case 0x75:
                dsp->channel[ch].adsrRates[0] = (ushort)rateValues[(val & 0xf) * 2 + 1];
                dsp->channel[ch].adsrRates[1] = (ushort)rateValues[((val & 0x70) >> 4) * 2 + 16];
                dsp->channel[ch].useGain = (val & 0x80) == 0;
                break;
            case 0x06:
            case 0x16:
            case 0x26:
            case 0x36:
            case 0x46:
            case 0x56:
            case 0x66:
            case 0x76:
                dsp->channel[ch].adsrRates[2] = (ushort)rateValues[val & 0x1f];
                dsp->channel[ch].sustainLevel = (ushort)((((val & 0xe0) >> 5) + 1) * 0x100);
                break;
            case 0x07:
            case 0x17:
            case 0x27:
            case 0x37:
            case 0x47:
            case 0x57:
            case 0x67:
            case 0x77:
                dsp->channel[ch].directGain = (val & 0x80) == 0;
                if ((val & 0x80) != 0)
                {
                    dsp->channel[ch].gainMode = (byte)((val & 0x60) >> 5);
                    dsp->channel[ch].adsrRates[3] = (ushort)rateValues[val & 0x1f];
                }
                else
                    dsp->channel[ch].gainValue = (ushort)((val & 0x7f) * 16);
                break;
            case 0x0c: dsp->masterVolumeL = (sbyte)val; break;
            case 0x1c: dsp->masterVolumeR = (sbyte)val; break;
            case 0x2c: dsp->echoVolumeL = (sbyte)val; break;
            case 0x3c: dsp->echoVolumeR = (sbyte)val; break;
            case 0x4c:
                for (int ch_2 = 0; ch_2 < 8; ch_2++)
                {
                    dsp->channel[ch_2].keyOn = (val & 1 << ch_2) != 0;
                    if (dsp->channel[ch_2].keyOn)
                    {
                        dsp->channel[ch_2].keyOn = false;
                        dsp->channel[ch_2].previousFlags = 0;
                        ushort samplePointer = (ushort)(dsp->dirPage + 4 * dsp->channel[ch_2].srcn);
                        dsp->channel[ch_2].decodeOffset = dsp->apu_ram[samplePointer];
                        dsp->channel[ch_2].decodeOffset |= (ushort)(dsp->apu_ram[samplePointer + 1 & 0xffff] << 8);
                        Fill(dsp->channel[ch_2].decodeBuffer, 0, 38);
                        dsp->channel[ch_2].gain = 0;
                        dsp->channel[ch_2].adsrState = (byte)(dsp->channel[ch_2].useGain ? 3 : 0);
                    }
                }
                break;
            case 0x5c:
                for (int ch_3 = 0; ch_3 < 8; ch_3++)
                {
                    dsp->channel[ch_3].keyOff = (val & 1 << ch_3) != 0;
                    if (dsp->channel[ch_3].keyOff)
                        dsp->channel[ch_3].adsrState = 4;
                }
                break;
            case 0x6c:
                dsp->reset = (val & 0x80) != 0;
                dsp->mute = (val & 0x40) != 0;
                dsp->echoWrites = (val & 0x20) == 0;
                dsp->noiseRate = (ushort)rateValues[val & 0x1f];
                break;
            case 0x7c: val = 0; break;
            case 0x0d: dsp->feedbackVolume = (sbyte)val; break;
            case 0x2d:
                for (int i = 0; i < 8; i++)
                    dsp->channel[i].pitchModulation = (val & 1 << i) != 0;
                break;
            case 0x3d:
                for (int i = 0; i < 8; i++)
                    dsp->channel[i].useNoise = (val & 1 << i) != 0;
                break;
            case 0x4d:
                for (int i = 0; i < 8; i++)
                    dsp->channel[i].echoEnable = (val & 1 << i) != 0;
                break;
            case 0x5d: dsp->dirPage = (ushort)(val << 8); break;
            case 0x6d: dsp->echoBufferAdr = (ushort)(val << 8); break;
            case 0x7d:
                dsp->echoDelay = (ushort)((val & 0xf) * 512);
                if (dsp->echoDelay == 0)
                    dsp->echoDelay = 1;
                break;
            case 0x0f:
            case 0x1f:
            case 0x2f:
            case 0x3f:
            case 0x4f:
            case 0x5f:
            case 0x6f:
            case 0x7f: dsp->firValues[ch] = (sbyte)val; break;
        }
        dsp->ram[adr] = val;
    }
}
