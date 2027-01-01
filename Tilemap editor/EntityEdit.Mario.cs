using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    partial class EntityEdit
    {
        public List<int> customEntities = new List<int>()
        {
            0x4, // Normal block
            0x5, // Mushroom
            0x6, // Fire flower
            0x7, // Mushroom block
            0x1c, // Mushroom block kaizo
            0x8, // Fire flower block
            0x1d, // Fire flower block kaizo
            0x9, // Kaizo block gnawty
            0xa, // Gnawty block
            0xb, // Normal kaizo block
            0xc, // Manky block
            0xd, // Kaizo block manky 
            0xe, // Yoshi block 
            0xf, // Kaizo block yoshi
            0x10, // Kritter block 
            0x11, // Kaizo block Kritter
            0x12, // Klap block 
            0x13, // Kaizo block Klap
            0x14, // PKlap block 
            0x15, // Kaizo block PKlap
            0x16, // Klump block 
            0x17, // Kaizo block Klump 
            0x18, // Zinger block 
            0x19, // Kaizo block Zinger 
            0x1a, // Star block 
            0x1b, // Kaizo block Star 

            0x1e, // Steel barrel block
            0x1f, // Vine barrel block
            0x20, // TNT barrel block

        };
        private int[] ThrowableBarrelCodes = new int[]
        {
            0x9255,
            0x92a9,
            0x92b7,
            0x92ef,
            0x9349,
            0x938f,
            0x9399,
            0xe3bb,
        };
        private void forRainbowMarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            forRainbowMarioToolStripMenuItem.Checked = !forRainbowMarioToolStripMenuItem.Checked;
        }

        private void RainbowMario()
        {
            if (!forRainbowMarioToolStripMenuItem.Checked)
                return;
            int pointer = (int)numericUpDown_entityPointer.Value;
            if (customEntities.Contains(pointer))
            {
                numericUpDown_entityType.Value = 0xe;
            }
            if (ThrowableBarrelCodes.Contains(pointer))
            {
                numericUpDown_entityType.Value = 0xf;
            }
        }

    }
}
