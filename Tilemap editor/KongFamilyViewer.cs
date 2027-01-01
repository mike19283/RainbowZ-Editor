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
    public partial class KongFamilyViewer : Form
    {
        /*
        Cranky	f29dd2	5e00	f29712	6c0	b9bca3	100
Cranky parallax	e7095e	36e0	eefc5d	240	b9bca3	100
        Candy	c01a41	6ee0	c01340	700	b9bac3	100
        Funky	f4a0fe	7000	f499fd	700	b9b983	100
            
        */
        //string[] dropdown = new string[] { "Cranky", "Cranky parallax", "Candy", "Funky" };
        string[] dropdown = new string[] 
        {
            "Cranky  /f29dd2/5e00/f29712/6c0/b9bca3/100",
            "Cranky parallax/e7095e/36e0/eefc5d/240/b9bca3/100",
            "Candy   /c01a41/6ee0/c01340/700/b9bac3/100",
            "Funky   /f4a0fe/7000/f499fd/700/b9b983/100",
            "Banana/cc64de/1f20/cc5d9e/700/b9af65/100",
            "Treehouse/cf84a0/8000/cf7da0/700/b9af65/100"
        };
        ROM rom;
        int tilemapOffset = 0;
        int tilemapSize = 0;
        public KongFamilyViewer(ROM rom)
        {
            InitializeComponent();
            comboBox1.Items.AddRange(dropdown);
            this.rom = rom;
            comboBox1.SelectedIndex = 0;
            button_view_Click(0, new EventArgs());
            
        }

        private void button_view_Click(object sender, EventArgs e)
        {
            pictureBox_kongFamily.Image = DrawImage();

        }

        private Image DrawImage()
        {
            var temp = comboBox1.Items[comboBox1.SelectedIndex].ToString().Split('/');
            temp = temp.Skip(1).ToArray();
            var img = temp.Select(e => Convert.ToInt32(e, 16)).ToArray();
            tilemapOffset = img[2];
            tilemapSize = img[3];
            return rom.DisplayImage(img[0], img[1], img[2], img[3], img[4], img[5]);
        }

        private void button_reverseTilemap_Click(object sender, EventArgs e)
        {
            rom.FlipImageInROM(tilemapOffset, tilemapSize);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    // Cranky attr
                    rom.Write16Skip1(0x80eb71, 0x2c60);
                    // Cranky x
                    rom.Write16Skip1(0x80eb44, 0x78);
                    // Lead kong x
                    rom.Write16Skip1(0x80eb38, 0x100 - 0x54);
                    // Trailing kong x
                    rom.Write16Skip1(0x80eb44, 0xe0);

                    break;
                case 2:
                    // Barrel attr
                    rom.Write16Skip1(0x80f087, 0x6660);
                    // Candy attr
                    rom.Write16Skip1(0x80f0ab, 0x2280);
                    // Candy x
                    rom.Write16Skip1(0x80f099, 0x40);
                    // Save barrel
                    rom.Write16Skip1(0x80f075, 0x60);
                    // Lead kong x
                    rom.Write16Skip1(0x80f048, 0xb0);
                    // Trailing kong x
                    rom.Write16Skip1(0x80f054, 0xe0);
                    // trailing kong x speed
                    rom.Write16Skip1(0x80f060, 0xeb00);
                    // kong x speed
                    rom.Write16Skip1(0x80f205, 0xf300);

                    break;
                case 3:
                    // Funky board attr
                    rom.Write16Skip1(0x80f51e, 0x2ec0);
                    // Funky attr
                    rom.Write16Skip1(0x80f4fa, 0x26a0);
                    // Funky x
                    rom.Write16Skip1(0x80f4e8, 0x80);
                    // Funky plane x
                    rom.Write16Skip1(0x80f4c4, 0xc0);
                    // Lead kong x
                    rom.Write16Skip1(0x80f497, 0xc0);
                    // Trailing kong x
                    rom.Write16Skip1(0x80f4a3, 0xe8);
                    // kong x speed
                    rom.Write16Skip1(0x80f4af, 0xf880);

                    break;
                default:
                    break;
            }
        }

        private void button_shift_Click(object sender, EventArgs e)
        {
            rom.Write16Skip1(0x808f8a, 0xaf40);
            rom.ShiftImageInROM(tilemapOffset, tilemapSize);

        }
    }
}
