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
    public partial class Ending : Form
    {
        ROM rom;
        // ogSize = 0x26
        int[] ogAddresses = new int[]
        {
            0xb8846f, 0xb88474, 0xb88479, 0xb8847e, 0xb88483, 0xb88488
        };
        int[] newSizes = new int[]
        {
            0x67, 0x62, 0x5d, 0x58, 0x53, 0x4e
        };
        /*
         * 1 - original: (0xb8846f, 0x26) new: (0xb8846f, 0x67)
        2 - original: (0xb88474, 0x26) new: (0xb88474, 0x62)
        3 - original: (0xb88479, 0x26) new: (0xb88479, 0x5d)
        4 - original: (0xb8847e, 0x26) new: (0xb8847e, 0x58)
        5 - original: (0xb88483, 0x26) new: (0xb88483, 0x53)
        6 - original: (0xb88488, 0x26) new: (0xb88483, 0x4e)

         */
        public Ending(ROM rom)
        {
            InitializeComponent();
            this.rom = rom;
            listBox_world.SelectedIndex = 0;

        }

        private void listBox_world_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = listBox_world.SelectedIndex;
            if (selectedIndex < 6)
            {
                button_set.Text = rom.Read8(ogAddresses[selectedIndex]) != 0x26 ? "Selected" : "Select";                
            }
            else
            {
                button_set.Text = ogAddresses.All(og => rom.Read8(og) == 0x26) ? "Selected" : "Select";
            }

        }

        private void button_set_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBox_world.SelectedIndex;
            // Set all to og
            foreach (var address in ogAddresses)
            {
                rom.Write8(address, 0x26);
            }
            if (selectedIndex < 6) 
            {
                rom.Write8(ogAddresses[selectedIndex], newSizes[selectedIndex]);
            }
            listBox_world_SelectedIndexChanged(0, new EventArgs());
            this.DialogResult = DialogResult.OK;

        }

    }
}
