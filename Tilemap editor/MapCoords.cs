using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class MapCoords : Form
    {
        bool load = true;
        ROM rom;
        DKCLevel thisLevel;
        public MapCoords(ROM rom, DKCLevel thisLevel)
        {
            InitializeComponent();
            this.rom = rom;
            this.thisLevel = thisLevel;
            numericUpDown_levelCode.Value = Global.levelCode;
            button_load_Click(0, new EventArgs());

        }

        private void button_load_Click(object sender, EventArgs e)
        {
            int lc = (int)numericUpDown_levelCode.Value;
            numericUpDown_x.Value = rom.Read8(rom.LEVELCOORDSX + lc);
            numericUpDown_y.Value = rom.Read8(rom.LEVELCOORDSY + lc);
            numericUpDown_z.Value = rom.Read8(rom.LEVELCOORDSZ + lc);

        }

        private void button_set_Click(object sender, EventArgs e)
        {
            int x, y, z, lc;
            x = (int)numericUpDown_x.Value;
            y = (int)numericUpDown_y.Value;
            z = (int)numericUpDown_z.Value;
            lc = (int)numericUpDown_levelCode.Value;

            rom.Write8(rom.LEVELCOORDSX + lc, x);
            rom.Write8(rom.LEVELCOORDSY + lc, y);
            rom.Write8(rom.LEVELCOORDSZ + lc, z);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (load)
                button_load_Click(0, new EventArgs());
            else
                button_set_Click(0, new EventArgs());
            

        }

        private void numericUpDown_levelCode_Click(object sender, EventArgs e)
        {
            load = true;
        }

        private void numericUpDown_levelCode_Click2(object sender, EventArgs e)
        {
            load = false;
        }

        private void numericUpDown_levelCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                button_load_Click(0, new EventArgs());
            }
        }
    }
}
