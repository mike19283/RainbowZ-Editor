using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public class Level
    {
        public int levelCode;
        ROM rom;
        public int xPos, yPos, zPos, yPosDisp;
        public int up, down, left, right;
        public int exitAddress;
        public int exit;
        public bool visible = false;
        public Dictionary<int, EntityKeyValue> keyValue;
        //List<LevelCoords> levelCoords = new List<LevelCoords>();
        Dictionary<string, int> exitEntities = new Dictionary<string, int>()
        {
            ["Jungle Hijinxs"] = 0xE8C7,
            ["Ropey Rampage"] = 0xEA25,
            ["Reptile Rumble"] = 0xE9DF,
            ["Coral Capers"] = 0xEAB1,
            ["Barrel Cannon Canyon"] = 0xEA6B,
            ["Winky's Walkway"] = 0xE935,
            ["Mine Cart Carnage"] = 0xEAC5,
            ["Bouncy Bonanza"] = 0xE953,
            ["Stop & Go Station"] = 0xE953,
            ["Millstone Mayhem"] = 0xEA2F,
            ["Vulture Culture"] = 0xE9AD,
            ["Tree Top Town"] = 0xE9AD,
            ["Forest Frenzy"] = 0xE98F,
            ["Temple Tempest"] = 0xEA89,
            ["Orang-utan Gang"] = 0xEA39,
            ["Clam City"] = 0xEAA7,
            ["Snow Barrel Blast"] = 0xE999,
            ["Slipslide Ride"] = 0xE9CB,
            ["Ice Age Alley"] = 0xE967,
            ["Croctopus Chase"] = 0xEABB,
            ["Torchlight Trouble"] = 0xE8E5,
            ["Rope Bridge Rumble"] = 0xE9FD,
            ["Oil Drum Alley"] = 0xE93F,
            ["Trick Track Trek"] = 0xE903,
            ["Elevator Antics"] = 0xE903,
            ["Poison Pond"] = 0xEA9D,
            ["Mine Cart Madness"] = 0xEA57,
            ["Blackout Basement"] = 0xEA07,
            ["Tanked Up Trouble"] = 0xE8DB,
            ["Manic Mincers"] = 0xE8BD,
            ["Misty Mine"] = 0xEA61,
            ["Loopy Lights"] = 0xEA7F,
            ["Platform Perils"] = 0xE92B,
        };

        public Level(int levelCode, ROM rom)
        {
            this.levelCode = levelCode;
            this.rom = rom;

            string str = rom.StringByLevelCode(levelCode);
            if (exitEntities.ContainsKey(str))
            {
                keyValue = rom.GetEntityKeyValue(exitEntities[str]);
                exit = keyValue[0x1375].values[0];
                exitAddress = keyValue[0x1375].address + 2;
                visible = true;
            }



            xPos = rom.Read8(rom.LEVELCOORDSX + levelCode);
            yPos = rom.Read8(rom.LEVELCOORDSY + levelCode);
            zPos = rom.Read8(rom.LEVELCOORDSZ + levelCode);
            yPosDisp = 0x100 - yPos;



            up = rom.Read8(rom.DIRECTIONUP + levelCode);
            down = rom.Read8(rom.DIRECTIONDOWN + levelCode);
            left = rom.Read8(rom.DIRECTIONLEFT + levelCode);
            right = rom.Read8(rom.DIRECTIONRIGHT + levelCode);

        }
        public Bitmap DrawOverworldLevel(Bitmap bmp, int mapZ)
        {
            if (mapZ != zPos)
            {
                return bmp;
            }
            if (!visible)
            {
                return bmp;
            }
            //if (!visible)
            //{
            //    return bmp;
            //}
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawEllipse(new Pen(Color.Red), xPos - 5, (0x100 - yPos) - 10, 10, 10);
                g.FillEllipse(new SolidBrush(Color.BlueViolet), xPos - 5, (0x100 - yPos) - 10, 10, 10);

                // assuming g is the Graphics object on which you want to draw the text
                GraphicsPath p = new GraphicsPath();
                p.AddString(
                    levelCode.ToString("X"),             // text to draw
                    FontFamily.GenericSansSerif,  // or any other font family
                    (int)FontStyle.Regular,      // font style (bold, italic, etc.)
                    g.DpiY * 10f / 72,       // em size
                    new Point(xPos - 10, 224 - yPos),              // location where to draw text
                    new StringFormat());          // set options here (e.g. center alignment)
                g.DrawPath(new Pen(new SolidBrush(Color.White), 6), p);
                g.DrawPath(new Pen(new SolidBrush(visible ? Color.Black : Color.Red), 4), p);
                g.DrawPath(new Pen(new SolidBrush(Color.Yellow), 1), p);
                // + g.FillPath if you want it filled as well
                //g.DrawString(Global.HexToString(levelCode), new Font(new FontFamily("Times New Roman"), 11.8f, FontStyle.Bold),new SolidBrush(Color.White), xPos - 10, 233 - yPos);
                //g.DrawString(Global.HexToString(levelCode), new Font(new FontFamily("Times New Roman"), 10f, FontStyle.Bold),new SolidBrush(Color.Black), xPos - 10, 236 - yPos);
            }
            return bmp;
        }
        public override string ToString()
        {
            return $"{levelCode.ToString("X")} - {rom.StringByLevelCode(levelCode)}";
        }
        public void WriteToRom()
        {
            //xPos = rom.Read8(levelCoordsX + levelCode);
            //yPos = rom.Read8(levelCoordsY + levelCode);
            //zPos = rom.Read8(levelCoordsZ + levelCode);
            rom.Write8(rom.LEVELCOORDSX + levelCode, xPos);
            rom.Write8(rom.LEVELCOORDSY + levelCode, yPos);
            rom.Write8(rom.LEVELCOORDSZ + levelCode, zPos);

        }
        public Level IsMouseInBounds (int x, int y)
        {
            int limit = 25;
            if (x > xPos - limit &&
                x < xPos + limit &&
                y > 0x100 - yPos - limit &&
                y < 0x100 - yPos + limit)
            {
                return this;
            }
            else
            {
                return null;
            }

        }
        public Level Clone(Level toClone)
        {
            Level cloned = new Level(toClone.levelCode, rom);
            cloned.xPos = toClone.xPos;
            cloned.yPos = toClone.yPos;
            cloned.zPos = toClone.zPos;
            cloned.left = toClone.left;
            cloned.right = toClone.right;
            cloned.up = toClone.up;
            cloned.down = toClone.down;
            cloned.visible = toClone.visible;
            cloned.exit = toClone.exit;
            cloned.exitAddress = toClone.exitAddress;
            cloned.yPosDisp = toClone.yPosDisp;
            return cloned;
        }
        public void WriteLocation()
        {
            rom.Write8(rom.LEVELCOORDSX + levelCode, xPos);
            rom.Write8(rom.LEVELCOORDSY + levelCode, yPos);
            rom.Write8(rom.LEVELCOORDSZ + levelCode, zPos);
        }
        public void WriteDirections()
        {
            rom.Write8(rom.DIRECTIONUP + levelCode, up);
            rom.Write8(rom.DIRECTIONDOWN + levelCode, down);
            rom.Write8(rom.DIRECTIONLEFT + levelCode, left);
            rom.Write8(rom.DIRECTIONRIGHT + levelCode, right);

        }
        public void CopyLevel(Level lvl)
        {
            if (lvl == null)
                return;
                if (levelCode == lvl.levelCode)
            {
                xPos = lvl.xPos;
                yPos = lvl.yPos;
                zPos = lvl.zPos;
                up = lvl.up;
                down = lvl.down;
                left = lvl.left;
                right = lvl.right;
                yPosDisp = lvl.yPosDisp;
            }
        }
        public void SetCoords(int x, int y)
        {
            if (x >= 256) x = 255;
            if (x < 0) x = 0;
            if (y >= 256) y = 255;
            if (y < 0) y = 0;

            xPos = x;
            yPos = 0x100 - y;
        }
        public void SetDirections(int u,int d,int l,int r)
        {
            up = u == 0 ? up : u;
            down = d == 0 ? down : d;
            left = l == 0 ? left : l;
            right = r == 0 ? right : r;
        }
    }
}
