using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class Entity
    {
        public int type;
        public int x;
        public int y;
        public int pointer;
        public int address;
        public ROM rom;
        public static int counter = 0;
        public int local;
        int xLvlStart;
        int lvlCode;
        public DKCLevel level;
        byte[] paramCountLut = new byte[] { 0, 1, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 2, 2, 1, 2, 0, 3, 1, 1, 1 };
        public int palettePointer = 0;
        public int defaultAnim = 0;
        public int orientation = 0;
        List<Color> palette;
        public Bitmap sprite;
        bool vertical;
        public int layer = 0;
        public int x_displacement;
        public int y_displacement;
        public int numInLevel = 0;
        public int numInROM = 0;
        public int numInLevelType = 0;
        public int numInROMType = 0;
        int idCode;
        int _145d;
        int _14c5;
        int _ff5;
        int _fc1;
        int _1375;
        int _13e9;
        public int[] wram = new int[0x2000];

        public Point width;
        Point[] xRangeByType = new Point[]
        {
            // 0
            new Point(0, 0),
            // 1
            new Point(0x120, 0x20),
            // 2
            new Point(0x120, 0x20),
            // 3
            new Point(0x120, 0x20),
            // 4
            new Point(0x154, 0x54),
            // 5
            new Point(0x120, 0x20),
            // 6
            new Point(0x120, 0x20),
            // 7
            new Point(0x1c0, 0xc0),
            // 8
            new Point(0x120, 0x20),
            // 9
            new Point(0, 0),
            // a
            new Point(0x120, 0x20),
            // b
            new Point(0x120, 0x20),
            // c
            new Point(0, 0),
            // d
            new Point(0, 0),
            // e
            new Point(0x120, 0x20),
            // f
            new Point(0x120, 0x20),
            // 10
            new Point(0x120, 0x20),
        };

        Dictionary<int, double> slope = new Dictionary<int, double>()
        {
            [0x0] = 270.0,
            [0x1] = 247.5,
            [0x2] = 225,
            [0x3] = 202.5,
            [0x4] = 180,
            [0x5] = 157.5,
            [0x6] = 135,
            [0x7] = 112.5,
            [0x8] = 90,
            [0x9] = 67.5,
            [0xa] = 45,
            [0xb] = 22.5,
            [0xc] = 0,
            [0xd] = 337.5,
            [0xe] = 315,
            [0xf] = 292.5,
        };
        Dictionary<int, int> xPositions = new Dictionary<int, int>()
        {
            [0x0] = 0,
            [0x1] = -4,
            [0x2] = -8,
            [0x3] = -12,
            [0x4] = -16,
            [0x5] = -12,
            [0x6] = -8,
            [0x7] = -4,
            [0x8] = 0,
            [0x9] = 4,
            [0xa] = 8,
            [0xb] = 12,
            [0xc] = 16,
            [0xd] = 12,
            [0xe] = 8,
            [0xf] = 4,
        };
        Dictionary<int, int> yPositions = new Dictionary<int, int>()
        {
            [0x0] = -16,
            [0x1] = -12,
            [0x2] = -8,
            [0x3] = -4,
            [0x4] = 0,
            [0x5] = 4,
            [0x6] = 8,
            [0x7] = 12,
            [0x8] = 16,
            [0x9] = 12,
            [0xa] = 8,
            [0xb] = 4,
            [0xc] = 0,
            [0xd] = -4,
            [0xe] = -8,
            [0xf] = -12,
        };
        public bool setEntity = false;
        public bool selected = false;
        public List<CrocPoint> crocPoints;
        public bool crocLoop = false;
        public int crocSpawnDirection = 0;
        public int crocSpawnDirection2 = 0;
        public int crocActivation = 0;
        public int crocLoopTo = 0;
        public int crocActivation2 = 0;
        public int crocOverallX = 0;
        public int crocOverallY = 0;
        public List<GnawtyWheel> gwPoints;
        public bool gwLoop = false;
        public int gwSpawnDirection = 0;
        public int gwSpawnDirection2 = 0;
        public int gwActivation = 0;
        public int gwLoopTo = 0;
        public int gwActivation2 = 0;
        public int gwOverallX = 0;
        public int gwOverallY = 0;
        public bool drawHitbox = false;


        public Entity(Int32 address, ROM rom, DKCLevel level)
        {
            this.level = level;
            xLvlStart = (level.lvlXBoundStart & 0xffff);
            this.rom = rom;
            lvlCode = Global.levelCode;
            type = rom.Read16(address + 0);
            x = rom.Read16(address + 2);
            y = rom.Read16(address + 4);
            pointer = rom.Read16(address + 6);
            this.address = address;
            local = counter++;
            //ScriptAndGraphic(level);
            width = FindWidth();
            ReadScript(pointer);
            if (wram[0xd45] == 0x57)
            {
                ReadCrocPoints();
            }
            if (wram[0xd45] == 0x71)
            {
                ReadGWPoints();
            }



            //CountVariety();
        }

        private void ScriptAndGraphic(DKCLevel level)
        {
            if  (type == 8)
            {
                return;
            }
            if (type == 1 || type == 0xf || type == 0xd || type == 0x11 || type == 0x12 || type == 0x2 || type == 0xb || type == 0x6 || type == 0x4)
            {
                ReadScript(pointer);
                if (wram[0xd45] == 0x1b)
                {
                    palettePointer = 0x881e;
                }
                if (wram[0xd45] == 0x1c) // Also tire
                {
                    palettePointer = 0x881e;
                }
                if (wram[0xd45] == 0x1e) // Pushable tire old
                {
                    palettePointer = 0x881e;
                }
                if (wram[0xd45] == 0x1d) // Pushable tire new
                {
                    palettePointer = 0x881e;
                }
                PlatformAttributes();

            }
            if (rom.CheckMario() && pointer < 0x8000)
            {
                ManualD11Fills();
            }
            if (palettePointer != 0 && level.form.displayGFX) 
                SetupGraphic();
            if (((type == 0xe || type == 2) && pointer < 0x8000 && rom.CheckMario()))
            {
                SetupGraphic();
            }
            if (wram[0xd45] == 0x68 || wram[0xd45] == 0x63)
                SetupGraphic();
            if (wram[0xd45] == 0x57)
            {
                ReadCrocPoints();
            }
            if (wram[0xd45] == 0x71)
            {
                ReadGWPoints();
            }

        }

        private void PlatformAttributes()
        {
            if (defaultAnim != 0 && palettePointer != 0)
            {
                return;
            }
            if (wram[0xd45] == 0x39) // Cave platform
            {
                defaultAnim = 0;
                wram[0xd11] = 0x2568;
                palettePointer = 0x88d2;
            }
        }

        private void ManualD11Fills()
        {
            const int palette0 = 0x86F2;
            var (blockUnhit, blockHit, mushroom, fireFlower) = 
                (0x2150, 0x2154, 0x214c, 0x2084);
            switch (pointer)
            {
                case 0x3:
                    //16ec
                    wram[0xd11] = 0x16ec;
                    palettePointer = palette0;
                    break;
                case 0x4:
                case 0x7:
                case 0x8:
                case 0xa:
                case 0xc:
                case 0xe:
                case 0x10:
                case 0x12:
                case 0x14:
                case 0x16:
                case 0x18:
                case 0x1a:
                case 0x1e:
                case 0x1f:
                case 0x20:
                    wram[0xd11] = blockUnhit;
                    palettePointer = palette0;
                    defaultAnim = 0;
                    break;
                case 0x9:
                case 0xb:
                case 0xd:
                case 0xf:
                case 0x11:
                case 0x13:
                case 0x15:
                case 0x17:
                case 0x19:
                case 0x1b:
                case 0x1c:
                case 0x1d:
                    wram[0xd11] = blockHit;
                    palettePointer = palette0;
                    defaultAnim = 0;
                    break;
                case 0x5:
                    wram[0xd11] = mushroom;
                    palettePointer = palette0;
                    defaultAnim = 0;
                    break;
                case 0x6:
                    wram[0xd11] = fireFlower;
                    palettePointer = palette0;
                    defaultAnim = 0;
                    break;
                default:
                    break;
            }
        }
        private void Write16ToD45(int val)
        {
            wram[0xd45] = (byte)(val >> 0);
            wram[0xd46] = (byte)(val >> 8);
        }

        public Entity(Int32 address, ROM rom, DKCLevel level, bool vertical, int layer)
        {
            this.vertical = vertical;
            this.layer = layer;
            this.level = level;
            xLvlStart = 0;
            this.rom = rom;
            lvlCode = Global.levelCode;
            type = rom.Read16(address + 0);
            x = rom.Read16(address + 2);
            y = rom.Read16(address + 4);
            pointer = rom.Read16(address + 6);
            this.address = address;
            local = 1 + counter++;
            //ScriptAndGraphic(level);
            width = FindWidth();

            var b = rom.objectIndexByCode;
            ReadScript(pointer);
            if (wram[0xd45] == 0x57)
            {
                ReadCrocPoints();
            }
            if (wram[0xd45] == 0x71)
            {
                ReadGWPoints();
            }


        }

        private void ReadCrocPoints()
        {
            crocPoints = new List<CrocPoint>();
            int address = (0xb60000 | wram[0x1375]) + 4;
            int lastX = x, lastY = y;
            while (rom.Read16(address) !=  0xfffd &&
                rom.Read16(address) !=  0xffff
                )
            {
                if (rom.Read16(address) == 0xfffe)
                {
                    address += 4;
                    continue;
                }
                int relX = rom.Read16(address + 0);
                int relY = rom.Read16(address + 2);
                relX = relX < 0x8000 ? relX : (0x10000 - relX) * -1;
                relY = relY < 0x8000 ? relY : (0x10000 - relY) * -1;
                crocOverallX += relX;
                crocOverallY += relX;

                lastX += relX;
                lastY += relY;

                CrocPoint point = new CrocPoint(lastX, lastY, address, relX, relY);
                crocPoints.Add(point);

                address += 4;
                crocLoop = rom.Read16(address) == 0xfffd;
            }
            if (crocLoop)
            {
                crocLoopTo = rom.Read16(address + 2);
            }
            crocSpawnDirection = wram[0x145d];
            crocActivation = wram[0x13e9];
            if (wram[0x1491] != 0)
            {
                crocActivation2 = wram[0x1491];
                crocSpawnDirection2 = wram[0x14c5];
            }

        }
        private void ReadGWPoints()
        {
            if (wram[0x1375] == 0)
            {
                return;
            }
            gwPoints = new List<GnawtyWheel>();
            int address = (0xb60000 | wram[0x1375]) + 4;
            int lastX = x, lastY = y;
            while (rom.Read16(address) !=  0xfffd &&
                rom.Read16(address) !=  0xffff
                )
            {
                if (rom.Read16(address) == 0xfffe)
                {
                    break;
                    //address += 4;
                    //continue;
                }
                int relX = rom.Read16(address + 0);
                int relY = rom.Read16(address + 2);
                relX = relX < 0x8000 ? relX : (0x10000 - relX) * -1;
                relY = relY < 0x8000 ? relY : (0x10000 - relY) * -1;
                gwOverallX += relX;
                gwOverallY += relX;

                lastX += relX;
                lastY += relY;
                GnawtyWheel point = new GnawtyWheel(lastX, lastY, address, relX, relY);
                gwPoints.Add(point);

                address += 4;
                gwLoop = rom.Read16(address) == 0xfffd;
            }
            if (gwLoop)
            {
                gwLoopTo = rom.Read16(address + 2);
            }
            gwSpawnDirection = wram[0x145d];
            gwActivation = wram[0x13e9];
            if (wram[0x1491] != 0)
            {
                gwActivation2 = wram[0x1491];
                gwSpawnDirection2 = wram[0x14c5];
            }

        }

        public Entity ()
        {

        }
        public Bitmap DrawEntity (Bitmap bmp, Form form, bool drawHitbox)
        {
            this.drawHitbox = drawHitbox;
            ScriptAndGraphic(level);
            x_displacement = x - xLvlStart;
            var dispIndex = local;
            if (vertical)
            {
                y_displacement = GetVerticalDisplacement(y);
                dispIndex--;
            }
            else
            {
                y_displacement = y ^ 0x1ff;
                y_displacement++;
            }
            if (idCode == 0x38)
            {
                bmp = DrawCannonDirections(bmp);
                int d = _14c5 & 0xf0;
                d >>= 3;
                int directionGFX = rom.Read16((_145d & 4) > 0 ? 0xbed9ae + d : 0xbed9ce + d);
                if (palette != null)
                    sprite = rom.ReadFromSpriteHeader(directionGFX, palette);

            }


            using (Graphics g = Graphics.FromImage(bmp))
            {
                if (sprite == null || !level.form.displayGFX)
                {
                    g.FillRectangle(new SolidBrush(Color.Black), x_displacement, y_displacement, 50, 50);
                    g.DrawRectangle(new Pen(Color.Red, 3), x_displacement, y_displacement, 50, 50);
                    g.DrawString(dispIndex.ToString("X"), form.Font, Brushes.White, x_displacement, y_displacement);
                    g.DrawString(pointer.ToString("X"), form.Font, Brushes.Red, x_displacement + 10, y_displacement + 10);
                }
                else
                {
                    g.DrawString(dispIndex.ToString("X"), form.Font, Brushes.White, x_displacement, y_displacement);

                    g.DrawImage(sprite, x_displacement - 0x80, y_displacement - 0x80);
                }
                Point width = rom.type_xBounds[type];
                int dif = Global.playerChecked ? 0x45 : 0;
                int yDif = Global.playerChecked ? 0x45 : 0;
                
                int xB = width.X - dif;
                int xE = width.Y + dif;
                int xB3 = 0x114 - dif;
                int xE3 = 0x14 + dif;
                int yB = 0;
                int yE = bmp.Height;
                switch (type)
                {
                    case 6:
                    case 0xf:
                    case 0x10:
                        yB = y_displacement - 0x20 - yDif;
                        yE = y_displacement + 0x100 - yDif;
                        break;
                    default:
                        break;
                }


                SolidBrush solidBrush = new SolidBrush(Color.FromArgb(0x40, 0, 0, 255));
                SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(0x40, 255, 0, 0));
                Pen pen1 = new Pen(Color.Yellow, 5);
                Pen pen2 = new Pen(Color.Green, 2);
                Pen pen3 = new Pen(Color.Red, 2);
                
                if (selected && Global.drawSpawnBox)
                {

                    int xStart = x_displacement - xB;
                    g.DrawLine(pen1, xStart, y_displacement - 30, xStart, y_displacement + 30);
                    int xEnd = x_displacement + xE;
                    g.DrawLine(pen1, xEnd, y_displacement - 30, xEnd, y_displacement + 30);
                    g.FillRectangle(solidBrush, xStart, yB, xEnd - xStart, yE - yB);

                    g.DrawLine(pen2, xStart, y_displacement - 30, xStart, y_displacement + 30);
                    g.DrawLine(pen2, xEnd, y_displacement - 30, xEnd, y_displacement + 30);

                    if (type == 3)
                    {
                        g.DrawLine(pen1, x_displacement - xB3, y_displacement - 30, x_displacement - xB3, y_displacement + 30);
                        g.DrawLine(pen1, x_displacement + xE3, y_displacement - 30, x_displacement + xE3, y_displacement + 30);

                        g.DrawLine(pen3, x_displacement - xB3, y_displacement - 30, x_displacement - xB3, y_displacement + 30);
                        g.DrawLine(pen3, x_displacement + xE3, y_displacement - 30, x_displacement + xE3, y_displacement + 30);
                        g.FillRectangle(solidBrush2, xStart + 0xc, yB, xEnd - xStart - 0x18, yE - yB);
                    }

                }

                if (wram[0xd45] == 0x57)
                {
                    DrawCrocPath(g, form);
                }
                if (wram[0xd45] == 0x71)
                {
                    DrawGWPath(g, form);
                }
                if (drawHitbox)
                {
                    DrawHitbox(g, form);
                }

            }
            return bmp;
        }

        private void DrawHitbox(Graphics g, Form form)
        {
            int index = 0;
            if (defaultAnim != 0)
            {
                if (defaultAnim == 0xd5)
                {
                    index = 0x15c0;
                }
                else
                    index = defaultAnim == 0 ? wram[0xd11] : rom.GetSpriteIndex(defaultAnim);
            }
            else
            {
                index = wram[0xd11];
                if (wram[0xd45] == 0x68)
                {
                    index = 0x2610;
                    palette = rom.ReadPalette(0xbc8d64)[0];
                }
                if (wram[0xd45] == 0x63)
                {
                    index = 0x15c0;
                    palette = rom.ReadPalette(0xbc8896)[0];
                }
            }
            if (index == 0)
                return;


            index /= 2;
            int address = 0xbb8000 | index;
            address = 0xbb0000 + rom.Read16(address);
            int xHitbox = Signed16Bit(rom.Read16(address + 0)); 
            int yHitbox = Signed16Bit(rom.Read16(address + 2));
            int width = Signed16Bit(rom.Read16(address + 4));
            int height = Signed16Bit(rom.Read16(address + 6));

            if ((wram[0xc69] & 0x4000) != 0)
            {
                // Do something if the condition is met
                xHitbox *= -1;
                width *= -1;
                xHitbox += width;
                width *= -1;
            }
            if ((wram[0xc69] & 0x8000) != 0)
            {
                // Do something if the condition is met
                yHitbox *= -1;
                height *= -1;
                yHitbox += height;
                height *= -1;
            }

            Pen pen = new Pen(Color.Red, 2);
            g.DrawRectangle(pen, x_displacement + xHitbox, y_displacement + yHitbox, width, height);


        }
        private int Signed16Bit(int n)
        {
            if (n > 0x7fff)
            {
                n -= 0x10000;
            }
            return n;
        }

        private void DrawCrocPath(Graphics g, Form form)
        {
            int crocIndex = 0;
            foreach (var ptn in crocPoints)
            {
                ptn.x_displacement = ptn.x - xLvlStart;
                if (vertical)
                {
                    ptn.y_displacement = GetVerticalDisplacement(ptn.y);
                }
                else
                {
                    ptn.y_displacement = ptn.y ^ 0x1ff;
                    ptn.y_displacement++;
                }


                g.DrawEllipse(new Pen(Color.Red, 3), ptn.x, ptn.y_displacement, 10, 10);
                g.DrawString(crocIndex.ToString("X"), form.Font, Brushes.White, ptn.x + 5, ptn.y_displacement + 5);
                crocIndex++;

            }
        }
        private void DrawGWPath(Graphics g, Form form)
        {
            if (wram[0x1375] == 0)
            {
                return;
            }

            int gwIndex = 0;
            foreach (var ptn in gwPoints)
            {
                ptn.x_displacement = ptn.x - xLvlStart;
                if (vertical)
                {
                    ptn.y_displacement = GetVerticalDisplacement(ptn.y);
                }
                else
                {
                    ptn.y_displacement = ptn.y ^ 0x1ff;
                    ptn.y_displacement++;
                }

                g.DrawEllipse(new Pen(Color.Orange, 3), ptn.x_displacement, ptn.y_displacement, 10, 10);
                g.DrawString(gwIndex.ToString("X"), form.Font, Brushes.White, ptn.x + 5, ptn.y_displacement + 5);
                gwIndex++;

            }
        }


        private Bitmap DrawCannonDirections(Bitmap bmp)
        {

            using (Graphics g = Graphics.FromImage(bmp))
            {
                int inDirection = (_14c5 & 0xf0) >> 4;
                int outDirection = (_14c5 & 0xf000) >> 12;
                double inX = 5*xPositions[inDirection] + x_displacement;
                double inY = -5*yPositions[inDirection] + y_displacement;
                double outX = 5*xPositions[outDirection] + x_displacement;
                double outY = -5*yPositions[outDirection] + y_displacement;
                var inPen = new Pen(Color.Red, 4.0f);
                var outPen = new Pen(Color.Green, 2.0f);
                var slopePen = new Pen(Color.Gold, 1.0f);
                var inPoint = new Point((int)inX, (int)inY);
                var outPoint = new Point((int)outX, (int)outY);
                var origin = new Point(x_displacement, y_displacement);
                //g.DrawLine(inPen, origin, inPoint);
                g.DrawLine(outPen, origin, outPoint);
                double slope;
                try
                {
                    slope = (origin.Y - outY) / (origin.X - outX);
                }
                catch (Exception ex)
                {
                    slope = 0;
                }
                var distanceX = _ff5 * ((_fc1 & 0xff00) >> 8);
                var distanceY = slope * distanceX;
                Point distance = new Point(distanceX, (int)distanceY);
                try
                {
                    //g.DrawLine(slopePen, origin, distance);
                }
                catch { }
                // In line
                // Y intercept = 0

            }
            return bmp;
        }
        public override string ToString()
        {
            string cat = "CustomSet - " + Global.FileNameParse(rom.fileName) + "-" + level.lvlName;
            string setMod = setEntity ? "*" : "";
            if (type == 5)
            {
                if (rom.sd.ReadCategory(cat).ContainsValue(pointer.ToString("X")))
                    return $"{local.ToString("X")} - {rom.sd.ReadCategory(cat).FirstOrDefault(e => e.Value == pointer.ToString("X")).Key}";
            }
            try
            {
                int index = rom.objectIndexByCode[pointer];
                if (!vertical)
                {
                    return $"{setMod}{local.ToString("X")} - {rom.objectStringByIndex[index]}{setMod}";
                }
                else
                {
                    return $"{setMod}Layer - {layer}: {(local - 1).ToString("X")} - {rom.objectStringByIndex[index]}{setMod}";
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return $"{setMod}{local.ToString("X")} - {pointer.ToString("X")}. Unknown Object";
            }
        }
        private int GetNextHighestPower (int num)
        {
            num--;
            num |= num >> 1;
            num |= num >> 2;
            num |= num >> 4;
            num |= num >> 8;
            num |= num >> 16;
            num++;
            return num;
        }
        public int GetVerticalDisplacement(int y)
        {
            int displacement = 0;
            // Top of image
            var topOG = level.theme & 0xffff;
            var topOfLevel = level.tilemapOffset & 0xffff;
            var dif = (topOfLevel / 4 - topOG / 4);
            var posInWhole = 0x7000 - y;
            displacement = posInWhole - dif;

            return displacement;
        }

        List<string> ReadScript(Int32 address)
        {
            try
            {
                defaultAnim = 0;

                address &= 0xffff;

                if (address > 0x8000)
                {
                    address |= 0x350000;
                }
                else
                {
                    //0xbbb154 - scripts start
                    int tempPointer = pointer * 4 + 8;
                    address = (int)rom.Read24(tempPointer + 0xbae09f);
                    //return new List<string>();
                }

                List<string> rtn = new List<string>();
                Stack<int> calls = new Stack<int>();


                string spaces = "";

                while (true)
                {
                    // Read command value
                    Int32 command = rom.Read16(ref address);

                    // What category is command?
                    if (command < 0x8000)
                    {
                        // Set array value
                        Int32 value = rom.Read16(ref address);
                        wram[command] = value;
                        if (command == 0xd45)
                        {
                            idCode = value;
                        }
                        if (command == 0x145d)
                        {
                            _145d = value;
                        }
                        if (command == 0x14c5)
                        {
                            _14c5 = value;
                        }
                        switch (command)
                        {
                            case 0xff5:
                                _ff5 = value;
                                break;
                            case 0xfc1:
                                _fc1 = value;
                                break;
                            case 0x1375:
                                _1375 = value;
                                break;
                            case 0x13e9:
                                _13e9 = value;
                                break;
                            default:
                                break;
                        }
                        rtn.Add(spaces + string.Format("[{0:x}] = {1:x}", command, value));
                    }
                    else
                    {
                        // Hard-coded call
                        command >>= 8;
                        UInt16[] values = new UInt16[paramCountLut[command - 0x80]];
                        for (int i = 0; i < values.Length; i++)
                        {
                            var v = rom.Read16(address);
                            values[i] = v;
                            switch (command)
                            {
                                case 0x81:
                                    defaultAnim = v;
                                    break;
                                case 0x88:
                                    palettePointer = v;
                                    break;
                                case 0x97:
                                    orientation = v;
                                    break;
                                default:
                                    break;
                            }
                        }

                        // Build a string
                        string txt = string.Format("{0:x} -> ", command);
                        for (int i = 0; i < values.Length; i++)
                        {
                            var value = rom.Read16(ref address);
                            txt += string.Format("{0:x} ", value);
                        }
                        // Command specific actions
                        switch (command)
                        {
                            case 0x80:
                                // Return
                                if (calls.Count <= 0)
                                {
                                    rtn.Add("==========");
                                    return rtn;
                                }

                                rtn.Add(Environment.NewLine);
                                address = calls.Pop();
                                spaces = new string(' ', calls.Count);
                                break;
                            case 0x82:
                                // Call
                                calls.Push(address);
                                address = values[0] + 0x350000;
                                spaces = new string(' ', calls.Count);
                                break;
                            default: rtn.Add(spaces + txt); break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                palettePointer = 0;
                defaultAnim = 0;
                orientation = 0;
                sprite = null;
                animation = null;
                return null;
            }
        }
        bool ReadScriptIsSameId(Int32 address, int id)
        {
            try
            {
                address &= 0xffff;

                if (address > 0x8000)
                {
                    address |= 0x350000;
                }
                else
                {
                    //0xbbb154 - scripts start
                    int tempPointer = pointer * 4;
                    address = (int)rom.Read24(tempPointer + 0xbbb154);
                    //return new List<string>();
                }

                Stack<int> calls = new Stack<int>();



                while (true)
                {
                    // Read command value
                    Int32 command = rom.Read16(ref address);

                    // What category is command?
                    if (command < 0x8000)
                    {
                        // Set array value
                        Int32 value = rom.Read16(ref address);
                        if (command == 0xd45)
                        {
                            return idCode == value;
                        }
                    }
                    else
                    {
                        // Hard-coded call
                        command >>= 8;

                        // Command specific actions
                        switch (command)
                        {
                            case 0x80:
                                // Return
                                if (calls.Count <= 0)
                                {
                                    return false;
                                }

                                address = calls.Pop();
                                break;
                            case 0x82:
                                // Call
                                calls.Push(address);
                                break;
                            default: break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        private void SetupGraphic ()
        {
            if (defaultAnim == 0 && wram[0xd11] == 0 && wram[0xd11] == 0)
                return;

            string key = defaultAnim.ToString() +
            palettePointer.ToString() +
            orientation.ToString();
            //if (Global.entitySprites.ContainsKey(key) && !rom.CheckMario())
            //{
            //    sprite = Global.entitySprites[key];
            //    return;
            //}

            palette = rom.ReadPalette(0xbc0000 | palettePointer)[0];

            int index = 0;
            if (defaultAnim != 0)
            {
                if (defaultAnim == 0xd5)
                {
                    index = 0x15c0;
                }
                else
                    index = defaultAnim == 0 ? wram[0xd11] : rom.GetSpriteIndex(defaultAnim);
            }
            else
            {
                index = wram[0xd11];
                if (wram[0xd45] == 0x68)
                {
                    index = 0x2610;
                    palette = rom.ReadPalette(0xbc8d64)[0];
                }
                if (wram[0xd45] == 0x63)
                {
                    index = 0x15c0;
                    palette = rom.ReadPalette(0xbc8896)[0];
                }
            }
            if (index == 0)
                return;
            try
            {
                sprite = rom.ReadFromSpriteHeader(index, palette);
                if ((orientation & 0x4000) > 0)
                {
                    sprite.RotateFlip(RotateFlipType.RotateNoneFlipX);
                }
                if ((orientation & 0x8000) > 0)
                {
                    sprite.RotateFlip(RotateFlipType.RotateNoneFlipY);
                }
                Global.entitySprites[key] = sprite;
            }
            catch
            {
                sprite = null;
                animation = null;
            }
        }
        private void SetupGraphicMario()
        {
            palette = rom.ReadPalette(0xbc0000 | palettePointer)[0];

            int index = rom.GetSpriteIndex(defaultAnim);
            try
            {
                sprite = rom.ReadFromSpriteHeader(index, palette);
                if ((orientation & 0x4000) > 0)
                {
                    sprite.RotateFlip(RotateFlipType.RotateNoneFlipX);
                }
                if ((orientation & 0x8000) > 0)
                {
                    sprite.RotateFlip(RotateFlipType.RotateNoneFlipY);
                }
            }
            catch
            {
                sprite = null;
                animation = null;
            }
        }
        public void WriteToROM()
        {

            if (rom.CheckSignature())
            {
                // 6f Kong entrance 
                if (wram[0xd45] == 0x6f && Global.bind1_1)
                {
                    Global.edit1_1 = false;
                    var entAddr = 0xbcbef0 + wram[0x1375] * 4;
                    rom.Write16(entAddr + 0, x);
                    rom.Write16(entAddr + 2, y);

                }
                // 4a save entrance
                if (idCode == 0x4a && Global.bindCheckpoints)
                {
                    Global.editCheckpoint = false;

                    // Entrance
                    // 3CBEF0
                    var entAddr = 0xbcbef0 + _1375 * 4;
                    rom.Write16(entAddr + 0, x);
                    rom.Write16(entAddr + 2, y);

                }
                if (wram[0xd45] == 0x58 && wram[0x100] == 0)
                {
                    int pAddress = 0xb60000 | wram[0x1375];
                    rom.Write16(pAddress + 4, x);
                    rom.Write16(pAddress + 6, y);
                }
            }

            if (type == 0xb)
            {
                rom.Write8(0xbdf993, 0xea);
                rom.Write16LDAConstant(0xbdf994, 0);
            }
            address = (address & 0xffff) | (Global.mod ? 0x430000 : 0xbd0000);
            rom.Write16(address + 0, type);
            rom.Write16(address + 2, x);
            rom.Write16(address + 4, y);
            rom.Write16(address + 6, pointer);

            if (wram[0xd45] == 0x57 && Global.UpdateCrocPoints)
            {
                WriteCrocToROM();
            }
            if (wram[0xd45] == 0x71 && Global.UpdateGnawtyPoints && wram[0x1375] != 0)
            {
                WriteGnawtyToROM();
            }

        }

        private void WriteCrocToROM()
        {
            int address = (0xb60000 | wram[0x1375]) + 4;
            CrocPoint lastPoint = new CrocPoint(x, y, address, 0, 0);
            for (int i = 0; i < crocPoints.Count; i++)
            {
                int addr = address + i * 4;
                CrocPoint point = crocPoints[i];
                // Relative points
                int relX = point.x - lastPoint.x;
                int relY = point.y - lastPoint.y;
                relX = relX >= 0 ? relX : 0x10000 + relX;
                relY = relY >= 0 ? relY : 0x10000 + relY;
                rom.Write16(addr + 0, relX);
                rom.Write16(addr + 2, relY);

                lastPoint = point;
            }
            if (crocLoop)
            {
                int loopAddress = lastPoint.address + 4;
                rom.Write16(loopAddress + 0, 0xfffd);
                rom.Write16(loopAddress + 2, crocLoopTo);
            }
            var script = rom.GetEntityKeyValue(pointer);
            int temp = crocActivation;
            int temp2 = crocActivation2;
            if (crocSpawnDirection >= 0x8000)
            {

            }
            rom.Write16(script[0x145d].address + 2, crocSpawnDirection);
            rom.Write16(script[0x13e9].address + 2, temp);
            if (crocSpawnDirection2 != 0)
            {
                rom.Write16(script[0x1491].address + 2, temp2);
                rom.Write16(script[0x14c5].address + 2, crocSpawnDirection2);
            }

        }
        private void WriteGnawtyToROM()
         {
            int address = (0xb60000 | wram[0x1375]) + 4;
            GnawtyWheel lastPoint = new GnawtyWheel(x, y, address, 0, 0);
            for (int i = 0; i < gwPoints.Count; i++)
            {
                int addr = address + i * 4;
                GnawtyWheel point = gwPoints[i];
                // Relative points
                int relX = point.x - lastPoint.x;
                int relY = point.y - lastPoint.y;
                relX = relX >= 0 ? relX : 0x10000 + relX;
                relY = relY >= 0 ? relY : 0x10000 + relY;
                rom.Write16(addr + 0, relX);
                rom.Write16(addr + 2, relY);

                lastPoint = point;
            }
            if (gwLoop)
            {
                int loopAddress = lastPoint.address + 4;
                rom.Write16(loopAddress + 0, 0xfffd);
                rom.Write16(loopAddress + 2, gwLoopTo);
            }
            var script = rom.GetEntityKeyValue(pointer);
            int temp = gwActivation;
            int temp2 = gwActivation2;
            if (gwSpawnDirection >= 0x8000)
            {

            }
            rom.Write16(script[0x145d].address + 2, gwSpawnDirection);
            rom.Write16(script[0x13e9].address + 2, temp);
            if (gwSpawnDirection2 != 0)
            {
                rom.Write16(script[0x1491].address + 2, temp2);
                rom.Write16(script[0x14c5].address + 2, gwSpawnDirection2);
            }

        }

        public void SetEntity(Entity entity)
        {
            this.type = entity.type;
            this.x = entity.x;
            this.y = entity.y;
            this.pointer = entity.pointer;
        }
        public Entity IsMouseInBounds(int x, int y)
        {
            if (x < x_displacement + 25 &&
                x > x_displacement - 25 &&
                y < y_displacement + 25 &&
                y > y_displacement - 25
                )
            {
                return this;
            }

                return null;
        }
        public void CountVariety()
        {
            // Pointers [1, e0)
            for (int pointer = 1; pointer < 0xe5; pointer++)
            {
                string temp = rom.levelNameByCode[pointer];
                if (temp.Contains("from") || temp.Contains("warp"))
                {
                    continue;
                }

                int address = rom.Read16(0xbd8000 + pointer * 2) + 0xbd0000;
                

                while (rom.Read16(address) != 0)
                {
                    int scriptPointer = rom.Read16(address + 6);

                    if (scriptPointer == this.pointer && pointer == Global.levelCode)
                    {
                        numInLevel++;
                        numInROM++;
                    }
                    else if (scriptPointer == this.pointer)
                    {
                        numInROM++;
                    }


                    address += 8;
                }

            }
        }
        public byte[] GetEntityAsBytes()
        {
            List<byte> @return = new List<byte>();
            WriteBytesToList(type, @return);
            WriteBytesToList(x, @return);
            WriteBytesToList(y, @return);
            WriteBytesToList(pointer, @return);
            return @return.ToArray();
        }
        private void WriteBytesToList(int num, List<byte> list)
        {
            list.Add((byte)(num >> 0));
            list.Add((byte)(num >> 8));
        }
        public Point FindWidth()
        {
            //Point width = xRangeByType[type];

            return width;

        }
        private int LeftEdge()
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                for (int y = 0; y < sprite.Height; y++)
                {
                    if (sprite.GetPixel(x,y) != Color.FromArgb(0,0,0,0))
                    {
                        return x;
                    }
                }
            }
            return -1;
        }
        public byte[] GetEntityBytes ()
        {
            List<byte> @return = new List<byte>();

            @return.Add((byte)(type >> 0));
            @return.Add((byte)(type >> 8));

            @return.Add((byte)(x >> 0));
            @return.Add((byte)(x >> 8));

            @return.Add((byte)(y >> 0));
            @return.Add((byte)(y >> 8));

            @return.Add((byte)(pointer >> 0));
            @return.Add((byte)(pointer >> 8));

            return @return.ToArray();
        }
    }
    public class CrocPoint
    {
        public int x = 0;
        public int y = 0;
        public int x_displacement = 0;
        public int y_displacement = 0;
        public int address = 0;
        public int relX = 0;
        public int relY = 0;
        public int ttlFromOrigin = 0;

        public CrocPoint (int x, int y, int address, int relX, int relY)
        {
            this.x = x;
            this.y = y;
            this.address = address;
            this.relX = relX;
            this.relY = relY;
        }
        public CrocPoint (int x, int y, int address)
        {
            this.x = x;
            this.y = y;
            this.address = address;
        }
        public CrocPoint (int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public override string ToString()
        {
            return $"({x.ToString("X")}, {y.ToString("X")})";
        }
    }
}
