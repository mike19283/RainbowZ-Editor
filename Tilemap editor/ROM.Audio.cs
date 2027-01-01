using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    partial class ROM
    {
        int[] gauss_table = new int[]
        {
            0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000,
            0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000, 0x000,
            0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001, 0x001,
            0x001, 0x001, 0x001, 0x002, 0x002, 0x002, 0x002, 0x002,
            0x002, 0x002, 0x003, 0x003, 0x003, 0x003, 0x003, 0x004,
            0x004, 0x004, 0x004, 0x004, 0x005, 0x005, 0x005, 0x005,
            0x006, 0x006, 0x006, 0x006, 0x007, 0x007, 0x007, 0x008,
            0x008, 0x008, 0x009, 0x009, 0x009, 0x00A, 0x00A, 0x00A,
            0x00B, 0x00B, 0x00B, 0x00C, 0x00C, 0x00D, 0x00D, 0x00E,
            0x00E, 0x00F, 0x00F, 0x00F, 0x010, 0x010, 0x011, 0x011,
            0x012, 0x013, 0x013, 0x014, 0x014, 0x015, 0x015, 0x016,
            0x017, 0x017, 0x018, 0x018, 0x019, 0x01A, 0x01B, 0x01B,
            0x01C, 0x01D, 0x01D, 0x01E, 0x01F, 0x020, 0x020, 0x021,
            0x022, 0x023, 0x024, 0x024, 0x025, 0x026, 0x027, 0x028,
            0x029, 0x02A, 0x02B, 0x02C, 0x02D, 0x02E, 0x02F, 0x030,
            0x031, 0x032, 0x033, 0x034, 0x035, 0x036, 0x037, 0x038,
            0x03A, 0x03B, 0x03C, 0x03D, 0x03E, 0x040, 0x041, 0x042,
            0x043, 0x045, 0x046, 0x047, 0x049, 0x04A, 0x04C, 0x04D,
            0x04E, 0x050, 0x051, 0x053, 0x054, 0x056, 0x057, 0x059,
            0x05A, 0x05C, 0x05E, 0x05F, 0x061, 0x063, 0x064, 0x066,
            0x068, 0x06A, 0x06B, 0x06D, 0x06F, 0x071, 0x073, 0x075,
            0x076, 0x078, 0x07A, 0x07C, 0x07E, 0x080, 0x082, 0x084,
            0x086, 0x089, 0x08B, 0x08D, 0x08F, 0x091, 0x093, 0x096,
            0x098, 0x09A, 0x09C, 0x09F, 0x0A1, 0x0A3, 0x0A6, 0x0A8,
            0x0AB, 0x0AD, 0x0AF, 0x0B2, 0x0B4, 0x0B7, 0x0BA, 0x0BC,
            0x0BF, 0x0C1, 0x0C4, 0x0C7, 0x0C9, 0x0CC, 0x0CF, 0x0D2,
            0x0D4, 0x0D7, 0x0DA, 0x0DD, 0x0E0, 0x0E3, 0x0E6, 0x0E9,
            0x0EC, 0x0EF, 0x0F2, 0x0F5, 0x0F8, 0x0FB, 0x0FE, 0x101,
            0x104, 0x107, 0x10B, 0x10E, 0x111, 0x114, 0x118, 0x11B,
            0x11E, 0x122, 0x125, 0x129, 0x12C, 0x130, 0x133, 0x137,
            0x13A, 0x13E, 0x141, 0x145, 0x148, 0x14C, 0x150, 0x153,
            0x157, 0x15B, 0x15F, 0x162, 0x166, 0x16A, 0x16E, 0x172,
            0x176, 0x17A, 0x17D, 0x181, 0x185, 0x189, 0x18D, 0x191,
            0x195, 0x19A, 0x19E, 0x1A2, 0x1A6, 0x1AA, 0x1AE, 0x1B2,
            0x1B7, 0x1BB, 0x1BF, 0x1C3, 0x1C8, 0x1CC, 0x1D0, 0x1D5,
            0x1D9, 0x1DD, 0x1E2, 0x1E6, 0x1EB, 0x1EF, 0x1F3, 0x1F8,
            0x1FC, 0x201, 0x205, 0x20A, 0x20F, 0x213, 0x218, 0x21C,
            0x221, 0x226, 0x22A, 0x22F, 0x233, 0x238, 0x23D, 0x241,
            0x246, 0x24B, 0x250, 0x254, 0x259, 0x25E, 0x263, 0x267,
            0x26C, 0x271, 0x276, 0x27B, 0x280, 0x284, 0x289, 0x28E,
            0x293, 0x298, 0x29D, 0x2A2, 0x2A6, 0x2AB, 0x2B0, 0x2B5,
            0x2BA, 0x2BF, 0x2C4, 0x2C9, 0x2CE, 0x2D3, 0x2D8, 0x2DC,
            0x2E1, 0x2E6, 0x2EB, 0x2F0, 0x2F5, 0x2FA, 0x2FF, 0x304,
            0x309, 0x30E, 0x313, 0x318, 0x31D, 0x322, 0x326, 0x32B,
            0x330, 0x335, 0x33A, 0x33F, 0x344, 0x349, 0x34E, 0x353,
            0x357, 0x35C, 0x361, 0x366, 0x36B, 0x370, 0x374, 0x379,
            0x37E, 0x383, 0x388, 0x38C, 0x391, 0x396, 0x39B, 0x39F,
            0x3A4, 0x3A9, 0x3AD, 0x3B2, 0x3B7, 0x3BB, 0x3C0, 0x3C5,
            0x3C9, 0x3CE, 0x3D2, 0x3D7, 0x3DC, 0x3E0, 0x3E5, 0x3E9,
            0x3ED, 0x3F2, 0x3F6, 0x3FB, 0x3FF, 0x403, 0x408, 0x40C,
            0x410, 0x415, 0x419, 0x41D, 0x421, 0x425, 0x42A, 0x42E,
            0x432, 0x436, 0x43A, 0x43E, 0x442, 0x446, 0x44A, 0x44E,
            0x452, 0x455, 0x459, 0x45D, 0x461, 0x465, 0x468, 0x46C,
            0x470, 0x473, 0x477, 0x47A, 0x47E, 0x481, 0x485, 0x488,
            0x48C, 0x48F, 0x492, 0x496, 0x499, 0x49C, 0x49F, 0x4A2,
            0x4A6, 0x4A9, 0x4AC, 0x4AF, 0x4B2, 0x4B5, 0x4B7, 0x4BA,
            0x4BD, 0x4C0, 0x4C3, 0x4C5, 0x4C8, 0x4CB, 0x4CD, 0x4D0,
            0x4D2, 0x4D5, 0x4D7, 0x4D9, 0x4DC, 0x4DE, 0x4E0, 0x4E3,
            0x4E5, 0x4E7, 0x4E9, 0x4EB, 0x4ED, 0x4EF, 0x4F1, 0x4F3,
            0x4F5, 0x4F6, 0x4F8, 0x4FA, 0x4FB, 0x4FD, 0x4FF, 0x500,
            0x502, 0x503, 0x504, 0x506, 0x507, 0x508, 0x50A, 0x50B,
            0x50C, 0x50D, 0x50E, 0x50F, 0x510, 0x511, 0x511, 0x512,
            0x513, 0x514, 0x514, 0x515, 0x516, 0x516, 0x517, 0x517,
            0x517, 0x518, 0x518, 0x518, 0x518, 0x518, 0x519, 0x519
        };
        public bool gauss_enabled = false;
        int output_sample_rate = 0;
        int loop_start;
        bool loop_enabled;
        bool user_pitch_enabled;
        int pitch_step_base;
        int input_sample_rate;
        //List<int> wav_data = new List<int>();
        //List<int> brr_data = new List<int>();
        private int cb_func;
        private int cb_data;
        private int cur_progress;
        private int last_progress;
        private int cb_progress;
        private int total_blocks;
        private int total_error;
        private int avg_error;
        private int min_error;
        private int max_error;

        public static void Resize(List<byte> list, int sz, byte c)
        {
            int cur = list.Count;
            if (sz < cur)
                list.RemoveRange(sz, cur - sz);
            else if (sz > cur)
            {
                if (sz > list.Capacity)//this bit is purely an optimisation, to avoid multiple automatic capacity changes.
                    list.Capacity = sz;
                list.AddRange(Enumerable.Repeat(c, sz - cur));
            }
        }
        public static void Resize(List<byte> list, int sz)
        {
            Resize(list, sz, 0);
        }

        public void ResetBrr()
        {
            loop_start = 0;
            loop_enabled = false;
            gauss_enabled = false;
            user_pitch_enabled = false;

            pitch_step_base = 0x1000;

            input_sample_rate = 32000;
            output_sample_rate = 32000;

            //wav_data.Clear();
            //brr_data.Clear();

            cb_func = 0;
            cb_data = 0;

            cur_progress = 0;
            last_progress = 0;
            cb_progress = 0;

            total_blocks = 0;
            total_error = 0;
            avg_error = 0;
            min_error = 0;
            max_error = 0;
        }

    public List<byte> DecodeBrr(List<byte> brr_data)
    {
        List<byte> wav_data = new List<byte>();
        if (!gauss_enabled)
        {
            // 7.8125 = 32000 / 0x1000
            output_sample_rate = (int)((double)(pitch_step_base) * 7.8125 + 0.5);
        }

        if (brr_data.Count == 0)
            return wav_data;

        Resize(brr_data, (brr_data.Count + 8) / 9 * 9, 0);
        brr_data[brr_data.Count - 1 - 9] |= 1;

        int data = 0;
        int[] sample = new int[8];  // 4 samples stored twice
        int[] last_sample = new int[2];
        int header = 0;
        int samp_i = 0;
        int brr_counter = 1;  // --1 == 0
        int pitch = 0x3000;  // decode 4 samples

        last_sample[0] = 0;
        last_sample[1] = 0;

        while (true)
        {
             while (pitch >= 0)
             {
                 pitch -= 0x1000;

                 if (--brr_counter == 0)
                 {
                    if ((header & 1) != 0)
                         return wav_data;

                    header = brr_data[data];
                    ++data;
                    brr_counter = 16;

                    if ((header & 3) == 1)
                        return wav_data; 
                 }
                 int range = header >> 4;
                 int filter = (header >> 2) & 3;

                 int samp = brr_data[data];
                 int s;

                 // the high nybble is decoded before the low nybble
                 if ((brr_counter & 1) != 0)
                 {
                     ++data;
                     s = (int)((samp & 0x0F) ^ 8) - 8;
                 }
                 else
                     s = (int)((samp >> 4) ^ 8) - 8;

                 if (range > 12)
                     s &= ~0x07FF;  // -2048 or 0
                 else
                     s = (s << range) >> 1;  // -16384 to 16383

                 // BRR accumulates to 17 bits, saturates to 16 bits, and then wraps to 15 bits

                 switch (filter)
                 {
                     // last[1] * 15 / 16
                     case 1:
                        s += last_sample[1];  // add 16/16
                        s += -last_sample[1] >> 4;  // add (-1)/16
                        // don't clamp - result does not overflow 16 bits
                        break;

               // last[1] * 61 / 32 - last[0] * 15 / 16
               case 2:
                s += last_sample[1] << 1;  // add 64/32
                s += -(last_sample[1] + (last_sample[1] << 1)) >> 5;  // add (-3)/32
                s += -last_sample[0];  // add (-16)/16
                s += last_sample[0] >> 4;  // add 1/16
                s = clamp(16, s);
               break;

               // last[1] * 115 / 64 - last[0] * 13 / 16
               case 3:
                s += last_sample[1] << 1;  // add 128/64
                s += -(last_sample[1] + (last_sample[1] << 2) + (last_sample[1] << 3)) >> 6;  // add (-13)/64
                s += -last_sample[0];  // add (-16)/16
                s += (last_sample[0] + (last_sample[0] << 1)) >> 4;  // add 3/16
                s = clamp(16, s);
                break;
               }

              s = (int)(s << 1) >> 1;  // wrap to 15 bits, sign-extend to 16 bits
              last_sample[0] = last_sample[1];
              last_sample[1] = s;  // 15-bit
              samp_i = (samp_i - 1) & 3;  // do this before storing the sample
              sample[samp_i] = s;  // 15-bit
              sample[samp_i + 4] = s;  // store twice
              }  // pitch loop


            // if (gauss_enabled)
            //  {
            //  const int32 p = pitch >> 4;
            //const int32 np = -p;
            //const int16* G4 = &gauss_table[-1 + np];
            //const int16* G3 = &gauss_table[255 + np];
            //const int16* G2 = &gauss_table[512 + p];
            //const int16* G1 = &gauss_table[256 + p];

            //// p is always < 0 and >= -256
            //// the first 3 steps wrap using a 15-bit accumulator
            //// the last step accumulates to 16-bits then saturates to 15-bits

            //s =  int32(G4[0] * samp[3]) >> 11;
            //  s += int32(G3[0] * samp[2]) >> 11;
            //  s += int32(G2[0] * samp[1]) >> 11;
            //  s =  int16(s << 1) >> 1;
            //  s += int32(G1[0] * samp[0]) >> 11;
            //  s = clamp<15>(s);

            //  s = (s* 0x07FF) >> 11;  // envx
            //  s = (s* 0x7F) >> 7;  // volume

            //  pitch += pitch_step_base;
            //  }
             //else
              //{
              int g = sample[samp_i + 3];
              pitch += 0x1000;
              

             g <<= 1;
             wav_data.Add((byte)g);
             }  // main loop
            return wav_data;
            }

        private int clamp(int v, int s)
        {
            int low = -1 << (v - 1);
            int high = (1 << (v - 1)) - 1;

            if (s > high)
             s = high;
            else if (s < low)
             s = low;

            return s;
        }
        public List<byte> Write_wav(List<byte> wave_data)
        {
            List<byte> os = new List<byte>();
            // 8 bytes
            //os.write("RIFF", 4);
            os.AddRange(Encoding.ASCII.GetBytes("RIFF"));
            write4(os, 36 + wave_data.Count * 2);

            os.AddRange(Encoding.ASCII.GetBytes("WAVE"));

            // 8 bytes
            //os.write("fmt ", 4);
            os.AddRange(Encoding.ASCII.GetBytes("fmt "));
            write4(os, 16);  // size

            // 16 bytes
            write2(os, 1);  // compression code (1 = PCM)
            write2(os, 1);  // channels
            write4(os, output_sample_rate);  // sample rate
            write4(os, output_sample_rate* 2);  // average bytes per second
            write2(os, 2);  // block align
            write2(os, 16);  // bits per sample

            // 8 bytes
            //os.write("data", 4);
            os.AddRange(Encoding.ASCII.GetBytes("data"));
            write4(os, wave_data.Count * 2);

            //for (std::vector<int16>::const_iterator i = wav_data.begin(); i != wav_data.end(); ++i)
             //write2(os, * i);
             foreach (var b in wave_data)
            {
                write2(os, b);
            }
            return os;
            }
        static void write2(List<byte> os, int s)
        {
            byte[] buf = new byte[2];

             buf[0] = (byte)s;
            buf[1] = (byte)(s >> 8);

            os.AddRange(buf);
        }



        static void write4(List<byte> os, int s)
        {
            byte[] buf = new byte[4];

            buf[0] = (byte)s;
            buf[1] = (byte)(s >> 8);
            buf[2] = (byte)(s >> 16);
            buf[3] = (byte)(s >> 24);

            os.AddRange(buf);
        }


    }
}
