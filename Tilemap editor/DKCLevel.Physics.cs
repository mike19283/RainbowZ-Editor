using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public partial class DKCLevel
    {
        static List<Bitmap> physics = new List<Bitmap>();
        static List<Bitmap> physicsXFlip = new List<Bitmap>();
        static List<Bitmap> physicsWater = new List<Bitmap>();
        static List<Bitmap> physicsXFlipWater = new List<Bitmap>();
        List<Bitmap> physicsPerTile = new List<Bitmap>();
        byte[] physicsBytes;
        public static bool displayPhysics = false;

        public static void GetPhysicsList()
        {
            for (int i = 0x00; i < 0x7f; i++)
            {
                var temp = new PhysicsTile();
                temp.phyType = i;
                temp.flipped = false;
                physics.Add(temp.DrawPhysics(false));

                var temp2 = new PhysicsTile();
                temp2.phyType = i;
                temp2.flipped = true;
                physicsXFlip.Add(temp2.DrawPhysics(false));

                var temp3 = new PhysicsTile();
                temp3.phyType = i;
                temp3.flipped = false;
                physicsWater.Add(temp3.DrawPhysics(true));

                var temp4 = new PhysicsTile();
                temp4.phyType = i;
                temp4.flipped = true;
                physicsXFlipWater.Add(temp4.DrawPhysics(true));

            }
        }
        private void GetPhysicsArray()
        {
            int offset = rom.physicsOffsets[headerIndex];
            int size = rom.physicsTileCount[headerIndex] * 2;
            physicsBytes = rom.ReadSubArray(offset, size, rom.rom.ToArray());
        }
        public Bitmap GetPhysicsByTile(int tileNumber, Bitmap bmp)
        {
            if (!displayPhysics)
            {
                return bmp;
            }
            //return bmp;
            if (tileNumber * 2 >= physicsBytes.Length)
            {
                return bmp;
            }
            using (Graphics g = Graphics.FromImage(bmp))
            {
                int physIndex = tileNumber * 2;
                int phy1 = physicsBytes[physIndex + 0];
                int phy2 = physicsBytes[physIndex + 1];
                bool flip = false;
                Bitmap p1Img = new Bitmap(16,32), p2Img = new Bitmap(16, 32);
                if (phy1 >= 0x80)
                {
                    phy1 &= 0x7f;
                    if (headerIndex == 0x5)
                    {
                        p1Img = physicsXFlipWater[phy1];
                    }
                    else
                    {
                        p1Img = physicsXFlip[phy1];
                    }
                }
                else
                {
                    if (headerIndex == 0x5)
                    {
                        p1Img = physicsWater[phy1];
                    }
                    else
                    {
                        p1Img = physics[phy1];
                    }
                }

                if (phy2 >= 0x80)
                {
                    phy2 &= 0x7f;
                    if (headerIndex == 0x5)
                    {
                        p2Img = physicsXFlipWater[phy2];
                    }
                    else
                    {
                        p2Img = physicsXFlip[phy2];
                    }

                }
                else
                {
                    if (headerIndex == 0x5)
                    {
                        p2Img = physicsWater[phy2];
                    }
                    else
                    {
                        p2Img = physics[phy2];
                    }
                }




                g.DrawImage(p1Img, 0, 0);
                g.DrawImage(p2Img, 16, 0);
            }


            return bmp;
        }

    }
}
