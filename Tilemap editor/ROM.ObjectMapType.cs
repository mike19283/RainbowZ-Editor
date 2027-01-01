using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public partial class ROM
    {
        public Point[] type_xBounds = new Point[]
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
        public Point type_Restriction = new Point(0x114, 0x14);
        public bool[] type_VRAMCheck = new bool[]
        {
            // 0
            false,
            // 1
            true,
            // 2
            false,
            // 3
            true,
            // 4
            true,
            // 5
            false,
            // 6
            true,
            // 7
            false,
            // 8
            false,
            // 9
            false,
            // a
            false,
            // b
            true,
            // c
            false,
            // d
            true,
            // e
            false,
            // f
            true,
            // 10
            true,
        };

        public Point Type_GetYBounds(int type)
        {
            switch (type)
            {
                case 0x6:
                case 0xf:
                case 0x10:
                    return new Point(0x100, 0x20);
                default:
                    return new Point(0, 0);
            }
            
        }

    }
}
