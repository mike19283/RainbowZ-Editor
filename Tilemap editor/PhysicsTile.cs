using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public class PhysicsTile
    {
        byte[] twoThirds = new byte[] { 1, 2, 2, 3, 4, 4, 5, 6, 6, 7, 8, 8, 9, 10, 10, 11, 12, 12 };
        public int phyType;
        public Bitmap phyTile;
        public bool flipped = false;
        bool firstL = false;
        bool firstR = false;
        public int startY = -1;
        public int endY = -1;
        public float slope = -1;
        public float b = -1;
        bool isWater = false;


        public Bitmap DrawPhysics(bool isWater)
        {
            this.isWater = isWater;
            int typeOG = phyType;
            Bitmap bmp = new Bitmap(16, 32);

            for (int yInverted = 32 - 1, yPC = 0; yInverted >= 0; yInverted--, yPC++)
            {
                for (int x = 0; x < 16; x++)
                {
                    phyType = typeOG;
                    bool flag = false;
                    Color clr;
                    if ((phyType & 0x40) > 0)
                    {
                        flag = true;
                        phyType &= 0x3f;

                    }
                    if (DidWeCollide(x, yPC))
                    {
                        if (x == 0)
                            firstL = true;
                        if (x == 15)
                            firstR = true;
                        if (!flag)
                            clr = Color.FromArgb(96, 255, 10, 20);
                        else

                            clr = Color.FromArgb(96, 10, 10, 255);                    }
                    else
                    {
                        if (firstL && x == 0)
                        {
                            startY = yInverted;
                            firstL = false;
                        }
                        if (firstR && x == 15)
                        {
                            endY = yInverted;
                            firstL = false;
                        }
                        clr = Color.FromArgb(96, 10, 255, 20);
                    }

                    bmp.SetPixel(x, yInverted, clr);
                }
            }
            using (Graphics g = Graphics.FromImage(bmp))
            {
                //g.DrawString($"{(phyType).ToString("X")}", new Font("Arial", 6.0f), new SolidBrush(Color.Black), 2, 0);
            }
            if (phyType >= 0x20 && isWater)
            {
                bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
            }
            phyTile = bmp;
            if (startY != -1 && endY != -1)
                slope = (endY - startY) / 16;

            return bmp;
        }


        // y = mx + b
        private bool DidWeCollide(int x, int y)
        {
            if (phyType == 0)
                return false;

            int b = y & 0xffe0;

            if (flipped)
                x ^= 0xf;

            int mx;
            if (!isWater)
            {
                mx = GetM(x, phyType);
            }
            else
            {
                mx = GetMWater(x, phyType);
                if (phyType >= 0x20)
                {
                    //mx *= -1;
                }
            }
            if (mx == 0xffff) return false;
            //if (mx >= 0x1f) return false;
            if (mx < 0) return false;

            //if (mx + b <= 0) return false;
            if (mx + b < y) return false;
            return true;
        }


        public int GetMWater(int a, int y)
        {
            y &= 0x1f;
            switch (y)
            {
                case 0:
                    return 0xffff;
                case 1:
                    return 0x1f;
                case 2:
                    return 0x17;
                case 3:
                    return 0xf;
                case 4:
                    return 0x7;
                case 5:
                    return a / 4;
                case 6:
                    return a / 4 + 4;
                case 7:
                    return a / 4 + 8;
                case 8:
                    return a / 4 + 0xc;
                case 9:
                    return a / 4 + 0x10;
                case 0xa:
                    return a / 4 + 0x14;
                case 0xb:
                    return a / 4 + 0x18;
                case 0xc:
                    return a / 4 + 0x1c;
                case 0xd:
                    return a / 2;
                case 0xe:
                    return a / 2 + 0x8;
                case 0xf:
                    return a / 2 + 0x10;
                case 0x10:
                    return a / 2 + 0x18;
                case 0x11:
                    return a - 8;
                case 0x12:
                    return a;
                case 0x13:
                    return a + 0x8;
                case 0x14:
                    return a + 0x10;
                case 0x15:
                    return a + 0x18;
                case 0x16:
                    return a * 4 - 0x30;
                case 0x17:
                    return a * 4 - 0x20;
                case 0x18:
                    return a * 4 - 0x10;
                case 0x19:
                    return a * 4;
                case 0x1a:;
                    return a * 4 + 0x10;
                case 0x1b:
                    a *= 4;
                    a -= 0x10;
                    if (a < 0xf)
                    {

                    }
                    else
                    {
                        a = 0xf;
                    }
                    return a;
                case 0x1c:
                    a *= 4;
                    a -= 0x10;
                    if (a < 0xf)
                    {

                    }
                    else
                    {
                        a = 0xf;
                    }
                    return a;
                case 0x1d:
                    return 0x1f;
                case 0x1e:
                    return 0xf;
                case 0x1f:
                    return 0xffff;
                case 0x20:
                    return 0xffff;
                case 0x21:
                    return 0x1f;
                case 0x22:
                    return 0x17;
                case 0x23:
                    a = twoThirds[a];
                    return a + 0x1c;
                case 0x24:
                    return a - 0xc;
                case 0x25:
                    return a - 0x8;
                case 0x26:
                    return a - 0x4;
                case 0x27:
                    return a - 0x0;
                case 0x28:
                    return a + 0x4;
                case 0x29:
                    return a + 0x8;
                case 0x2a:
                    return a + 0xc;
                case 0x2b:
                    return a + 0x10;
                case 0x2c:
                    return a + 0x14;
                case 0x2d:
                    return a + 0x18;
                case 0x2e:
                    return a + 0x1c;
                case 0x2f:
                    return a * 2 - 0x18;
                case 0x30:
                    return a * 2 - 0x10;
                case 0x31:
                    return a * 2 - 0x8;
                case 0x32:
                    return a * 2 - 0x0;
                case 0x33:
                    return a * 2 + 0x8;
                case 0x34:
                    return a * 2 + 0x10;
                case 0x35:
                    return a * 2 + 0x18;
                case 0x36:
                    return a * 4 - 0x30;
                case 0x37:
                    return a * 4 - 0x20;
                case 0x38:
                    return a * 4 - 0x10;
                case 0x39:
                    return a * 4 - 0x0;
                case 0x3a:
                    return a * 4 + 0x10;
                case 0x3b:
                    a = a * 4 - 0x10;
                    if (a - 0xf < 0)
                        a = 0xf;
                    return a;
                case 0x3c:
                    a = a * 4 - 0x10;
                    if (a - 0xf < 0)
                        a = 0xf;
                    return a;
                case 0x3d:
                    return 0x1f;
                case 0x3e:
                    return 0xf;
                default:
                    return 0x1f;
            }
        }
        public int GetM(int a, int y)
        {
            y &= 0x3f;
            switch (y)
            {
                case 0:
                    return 0x1f;
                case 1:
                    return 0x1f;
                case 2:
                    return 0x1b;
                case 3:
                    return 0x17;
                case 4:
                    return 0x13;
                case 5:
                    return 0xf;
                case 6:
                    return 0xb;
                case 7:
                    return 0x7;
                case 8:
                    return 0x3;
                case 9:
                    return a / 4;
                case 0xa:
                    return a / 4 + 4;
                case 0xb:
                    return a / 4 + 8;
                case 0xc:
                    return a / 4 + 0xc;
                case 0xd:
                    return a / 4 + 0x10;
                case 0xe:
                    return a / 4 + 0x14;
                case 0xf:
                    return a / 4 + 0x18;
                case 0x10:
                    return a / 4 + 0x1c;
                case 0x11:
                    return a / 2 - 4;
                case 0x12:
                    return a / 2;
                case 0x13:
                    return a / 2 + 0x4;
                case 0x14:
                    return a / 2 + 8;
                case 0x15:
                    return a / 2 + 0xc;
                case 0x16:
                    return a / 2 + 0x10;
                case 0x17:
                    return a / 2 + 0x14;
                case 0x18:
                    return a / 2 + 0x18;
                case 0x19:
                    return a / 2 + 0x1c;
                case 0x1a:
                    a = twoThirds[a];
                    return a - 0x8;
                case 0x1b:
                    a = twoThirds[a];
                    return a - 0x4;
                case 0x1c:
                    a = twoThirds[a];
                    return a - 0x0;
                case 0x1d:
                    a = twoThirds[a];
                    return a + 0x4;
                case 0x1e:
                    a = twoThirds[a];
                    return a + 0x8;
                case 0x1f:
                    a = twoThirds[a];
                    return a + 0xc;
                case 0x20:
                    a = twoThirds[a];
                    return a + 0x10;
                case 0x21:
                    a = twoThirds[a];
                    return a + 0x14;
                case 0x22:
                    a = twoThirds[a];
                    return a + 0x18;
                case 0x23:
                    a = twoThirds[a];
                    return a + 0x1c;
                case 0x24:
                    return a - 0xc;
                case 0x25:
                    return a - 0x8;
                case 0x26:
                    return a - 0x4;
                case 0x27:
                    return a - 0x0;
                case 0x28:
                    return a + 0x4;
                case 0x29:
                    return a + 0x8;
                case 0x2a:
                    return a + 0xc;
                case 0x2b:
                    return a + 0x10;
                case 0x2c:
                    return a + 0x14;
                case 0x2d:
                    return a + 0x18;
                case 0x2e:
                    return a + 0x1c;
                case 0x2f:
                    return a * 2 - 0x18;
                case 0x30:
                    return a * 2 - 0x10;
                case 0x31:
                    return a * 2 - 0x8;
                case 0x32:
                    return a * 2 - 0x0;
                case 0x33:
                    return a * 2 + 0x8;
                case 0x34:
                    return a * 2 + 0x10;
                case 0x35:
                    return a * 2 + 0x18;
                case 0x36:
                    return a * 4 - 0x30;
                case 0x37:
                    return a * 4 - 0x20;
                case 0x38:
                    return a * 4 - 0x10;
                case 0x39:
                    return a * 4 - 0x0;
                case 0x3a:
                    return a * 4 + 0x10;
                case 0x3b:
                    a = a * 4 - 0x10;
                    if (a - 0xf < 0)
                        a = 0xf;
                    return a;
                case 0x3c:
                    a = a * 4 - 0x10;
                    if (a - 0xf < 0)
                        a = 0xf;
                    return a;
                case 0x3d:
                    return 0x1f;
                case 0x3e:
                    return 0xf;
                default:
                    return 0x1f;
            }
        }
        // Find equation of line
        public void GetPrimaryLine (int x, int y)
        {
            b = FindB(x + 0, y + startY, slope);
        }
        private float FindB(int x, int y, float m)
        {
            return y - (m * x);
        }

    }
}
