using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public class StagePath
    {
        public Level start;
        public Level end;
        public Level clear;
        public bool visible = true;
        public bool writeAssumed = true;
        public bool writeSave = true;

        public StagePath(Level clear, Level start, Level end)
        {
            this.start = start;
            this.end = end;
            this.clear = clear;
        }
        public StagePath()
        {

        }
        public override string ToString()
        {
            return $"{clear} ({start},{end})";
        }

        internal Bitmap DrawOverworldPath(Bitmap bmp, int mapIndex, int editModeIndex)
        {
            int sX = start.xPos;
            int eX = end.xPos;
            int sY = 0x100 - start.yPos;
            int eY = 0x100 - end.yPos;
            if (!visible)
            {
                return bmp;
            }
            //if ((index % 2) == 1 && )
            int startZ = start.zPos;
            int endZ = end.zPos;
            int dif = Math.Abs(startZ - endZ);
            if ((mapIndex == startZ || mapIndex == endZ))
            {
                if (mapIndex == startZ && mapIndex != endZ)
                {
                    if (start.right == end.levelCode)
                    {
                        eX += 0x100;

                    }
                    else if (start.left == end.levelCode)
                    {
                        eX += -0x100;
                    }
                    var mxb = GetMXB(new Point(sX, sY), new Point(eX, eY));
                    if (start.right == end.levelCode)
                    {
                        eX = 0x100;
                    }
                    else if (start.left == end.levelCode)
                    {
                        eX = 0;
                    }
                    eY = (int)(mxb.Item1 * eX + mxb.Item2);
                }
                else if (mapIndex == endZ && mapIndex != startZ)
                {
                    if (start.left == end.levelCode)
                    {
                        sX += 0x100;
                    }
                    else if (start.right == end.levelCode)
                    {
                        sX += 0;
                    }
                    var mxb = GetMXB(new Point(sX, sY), new Point(eX, eY));
                    if (start.right == end.levelCode)
                    {
                        sX = 0;
                    }
                    else if (start.left == end.levelCode)
                    {
                        sX = 0x100;
                    }
                    eY = (int)(mxb.Item1 * eX + mxb.Item2);
                }

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    sX = InMiddle(sX);
                    sY = InMiddle(sY);
                    eX = InMiddle(eX);
                    eY = InMiddle(eY);
                    Point startI = new Point(sX, sY);
                    Point endI = new Point(eX, eY);
                    if (writeSave)
                    {
                        g.DrawLine(new Pen(Color.Green, 3), startI, endI);
                    }
                    else
                    {
                        g.DrawLine(new Pen(Color.Red, 3), startI, endI);
                    }
                    if (editModeIndex == 1)
                    {

                    }
                }
            }
            return bmp;
        }

        private int InMiddle(int sX)
        {
            sX = sX < 0 ? 0 : sX;
            sX = sX > 255 ? 255 : sX;
            return sX;
        }

        private int GetAvgBefore(Level start, Level end)
        {
            if (start.yPos <= end.yPos)
            {
                int dif = end.yPos - start.yPos;
                int avg = dif / 2;
                int newY = avg + start.yPos;
                return 0x100 - newY;
            }
            else
                return 0x100 - (((start.yPos - end.yPos) / 2) - start.yPos) * -1;
        }

        private int GetAvgYAfter(Level start, Level end)
        {
            if (start.yPos <= end.yPos)
            {
                int dif = end.yPos - start.yPos;
                int avg = dif / 2;
                int newY = avg + start.yPos;
                return 0x100 - newY;
            }
            else
                return 0x100 - (((start.yPos - end.yPos) / 2) - start.yPos) * -1;
        }
        private Tuple<double,double> GetMXB (Point a, Point b)
        {
            double slope = (double)(b.Y - a.Y) / (b.X - a.X);
            double yI = a.Y - a.X * slope;
            return new Tuple<double, double>(slope, yI);
        }
        public void WriteStagePath()
        {
            start.WriteDirections();
            end.WriteDirections();
        }
    }
}
