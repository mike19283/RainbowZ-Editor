using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class DKCLevel
    {
        public int bananaMapOffset = 0;
        public List<Banana> bananas;

        public List<Banana> ReadBananaMap()
        {
            List<Banana> @return = new List<Banana>();
            int _30 = rom.Read8(0xb8b41d + levelCode);
            _30 *= 2;
            int pointer = rom.Read16(0xb8c0e1 + _30);
            bananaMapOffset = 0xb8c0e1 + pointer;
            for (int address = 0xb8c0e1 + pointer, i = 0; rom.Read16(address) != 0; address += 4, i++)
            {
                @return.Add(new Banana(address, rom, this, i));
            }
            return @return;
        }
        public void ClearBananaMap()
        {
            int _30 = rom.Read8(0xb8b41d + levelCode);
            _30 *= 2;
            int pointer =  rom.Read16(0xb8c0e1 + _30);
            rom.Write16(0xb8c0e1 + pointer, 0);
        }
        public void ReadBananaPatternsFromROM()
        {
            if (bulk)
                return;
            if (Global.bananaPatterns == null)
            {
                Global.bananaPatterns = new List<BananaPattern>();
            }
            else
            {
                return;
            }
            try
            {
                if (rom.countryCode != 1)
                {
                    return;
                }
                //b8d631 - pattern array
                int address = 0xb8d631;
                int endAddress = 0xb8dd8a;
                int dataLength = 0;
                for (int i = 1; true; i++)
                {
                    int arrayAddress = rom.BANANAPATTERNARRAYSTART + i * 2;
                    int value = rom.Read16(arrayAddress);
                    int _5c = rom.BANANAPATTERNARRAYSTART + value;
                    if (value == 0x759)
                    {

                    }
                    if (dataLength > 0x663 || i * 2 > 0x102 || (rom.CheckMario() && i * 2 > 0x1e))
                        break;
                    BananaPattern _ = new BananaPattern(rom, i, value, _5c, arrayAddress);
                    Global.bananaPatterns.Add(ParseBananaPattern(value, _));
                    dataLength += _.DataSize() + 2;

                }

            }
            catch (Exception ex)
            {
                //throw new Exception(ex.Message);
                //MessageBox.Show(ex.Message);
            }
            

        }

        private BananaPattern ParseBananaPattern(int patternAddress, BananaPattern bananaPattern)
        {
            // 38A246-38A507 (0x2C2 bytes)    German level names--unused in U v1.0

            //b8d631 - pattern array
            int _5c = 0xb8d631 + patternAddress;

            List<int> bitPatterns = new List<int>();
            int carry = 0;
            int x = 0, y = 0;
            int a = 0, _64 = 0, _66 = 0, _5a = 0, _4c = 0;

            //        __LDA $c0df            // PC[b8b613]={ad df c0   }  s4
            //        __STA $5c              // PC[b8b616]={85 5c      }  s4
            //        __LDA ($5c),Y          // PC[b8b618]={b1 5c      }  s4
            //        __CLC                  // PC[b8b61a]={18         }  s4
            //        __ADC $5c              // PC[b8b61b]={65 5c      }  s4
            //        __STA $5c              // PC[b8b61d]={85 5c      }  s4
            //        __LDA ($5c)            // PC[b8b61f]={b2 5c      }  s4
            //        __AND #$00ff           // PC[b8b621]={29 ff 00   }  s4
            //        Payload Size
            //        __STA $5a              // PC[b8b624]={85 5a      }  s4
            
            _5a = rom.Read8(_5c);
            bananaPattern.width = _5a;

            //a_b8b580_b8b64a:	__LDA $7ec002,X        // PC[b8b64a]={bf 02 c0 7e}  s4
            //        __STA $6a              // PC[b8b64e]={85 6a      }  s4
            //        __LDY #$0001           // PC[b8b650]={a0 01 00   }  s4
            y = 1;
            //        __LDA ($5c),Y          // PC[b8b653]={b1 5c      }  s4
            a = rom.Read16(_5c + y);
            bananaPattern.height = a & 0xff;
            //        __ASL A                // PC[b8b655]={0a         }  s4
            a *= 2;
            //        __AND #$007f           // PC[b8b656]={29 7f 00   }  s4
            a &= 0x7f;
            //        __TAX                  // PC[b8b659]={aa         }  s4
            x = a;
            //        __LDA $b8b7ad,X        // PC[b8b65a]={bf ad b7 b8}  s4
            a = rom.Read16(0xb8b7ad + x);
            //        __STA $66              // PC[b8b65e]={85 66      }  s4
            _66 = a;
            //        __STA $64              // PC[b8b660]={85 64      }  s4
            _64 = a;
            //        __LDX $53              // PC[b8b662]={a6 53      }  s4
            //        __INY                  // PC[b8b664]={c8         }  s4
            y++;
  
            // Payload
            _5a = rom.Read16(_5c) & 0xff;

        a_b8b665:;
            //        a_b8b580_b8b665: __LDA($5c),Y          // PC[b8b665]={b1 5c      }  s4
            a = rom.Read16(_5c + y++);
            //bananaPattern.data.Add((byte)a);
            //                __INY                  // PC[b8b667]={c8         }  s4
            //            __INY                  // PC[b8b668]={c8         }  s4
            y++;
            //            __SEC                  // PC[b8b669]={38         }  s4
            carry = 1;
        //a_b8b580_b8b66a: __ROR A                // PC[b8b66a]={6a         }  s4
        a_b8b66a:;
            RORA(ref a, ref carry);
            //			▲▲BEQ $= _b665          // PC[b8b66b]={f0 f8      }  s4
            if (a == 0)
                goto a_b8b665;
            //            __ROR $64              // PC[b8b66d]={66 64      }  s4
            RORVAR(ref _64, ref carry);
            //			▲▲BCC $= _b66a          // PC[b8b66f]={90 f9      }  s4
            if (carry == 0)
                goto a_b8b66a;
            //            __STA $4c              // PC[b8b671]={85 4c      }  s4
            _4c = a;
            //            __LDA $64              // PC[b8b673]={a5 64      }  s4
            a = _64;
            //            __STA $7e0000,X        // PC[b8b675]={9f 00 00 7e}  s4
            bitPatterns.Add(a);
            //            __LDA $66              // PC[b8b679]={a5 66      }  s4
            a = _66;
            //            __STA $64              // PC[b8b67b]={85 64      }  s4
            _64 = a;
            //            __LDA $4c              // PC[b8b67d]={a5 4c      }  s4
            a = _4c;
            //            __DEC $5a              // PC[b8b681]={c6 5a      }  s4
            _5a--;
            //            __CLC                  // PC[b8b683]={18         }  s4
            carry = 0;
            //			▲▲BNE $= _b66a          // PC[b8b684]={d0 e4      }  s4
            if (_5a != 0)
                goto a_b8b66a;
            Bitmap bmp = ConstructBananaPatternWhole(bitPatterns);
            bananaPattern.bmp = bmp;
            bananaPattern.bitPatterns = bitPatterns;
            // Data size

            bananaPattern.SetData();

            return bananaPattern;
        }
        public void RORA (ref int a, ref int carry)
        {
            int c = a % 2;
            a |= (carry << 16);
            a /= 2;
            carry = c;
        }
        public void RORVAR (ref int var, ref int carry)
        {
            int c = var % 2;
            var |= (carry << 16);
            var /= 2;
            carry = c;
        }
        public Bitmap ConstructBananaPatternWhole (List<int> patternList)
        {
            int overlap = 8;
            int width = patternList.Count;
            int height = 0;
            List<Bitmap> patternSet = new List<Bitmap>();
            foreach (var p in patternList)
            {
                Bitmap _ = ConstructBananaPatternColumn(p);
                if (_.Height > height)
                    height = _.Height;
                patternSet.Add(_);
            }

            Bitmap bmp = new Bitmap(width * (0x10 - overlap) + overlap, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int i = 0; i < patternSet.Count; i++)
                {
                    Bitmap img = patternSet[i];
                    Rectangle src = new Rectangle(0, 0, img.Width, img.Height);
                    Rectangle dest = new Rectangle(i * (0x10 - overlap), 0, 0x10, img.Height);
                    g.DrawImage(img, dest, src, GraphicsUnit.Pixel);
                }
            }

            return bmp;
        }
        public Bitmap ConstructBananaPatternColumn (int patternSingle)
        {
            int overlap = 8;
            int height = 0x10 * 0x10 - 0x10 * overlap;
            //int height = Global.FindHighestSetBitPosition(patternSingle)
                //- Global.FindLowestSetBitPosition(patternSingle) + 1;
            //int height = 0x10 - Global.FindLowestSetBitPosition(patternSingle) + 1;
            //Bitmap bmp = new Bitmap(0x10, height * (0x10 - overlap));
            Bitmap bmp = new Bitmap(0x10, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                //if (patternSingle == 0)
                //{
                //    bmp = new Bitmap(8, 1);
                //    g.DrawLine(new Pen(new SolidBrush(Color.White)), 0, 0, 8, 0);
                //    return bmp;
                //}
                int drawIndex = 0;
                for (int i = 0; i < 16; i++)
                {
                    int bit = (patternSingle & (1 << i));
                    if (bit != 0)
                    {
                        Bitmap img = rom.ReadFromSpriteHeader(0x1938, rom.ReadPalette(0xBC86F2)[0]);
                        Rectangle src = new Rectangle(0x79, 0x77, 0x10, 0x10);
                        Rectangle dest = new Rectangle(0, (0x10 - i) * (0x10 - overlap), 0x10, 0x10);
                        g.DrawImage(img, dest, src, GraphicsUnit.Pixel);
                        drawIndex++;
                    }

                }
            }
            return bmp;
        }

    }
}
