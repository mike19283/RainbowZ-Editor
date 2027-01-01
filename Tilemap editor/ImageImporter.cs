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
    public partial class ImageImporter : Form
    {
        ROM rom;
        List<string> imageSizes = new List<string>();
        string[] imageInfo = new string[] 
        {
            "Main Overworld/c116f1/7000/c10ff0/700/b9be03/100",
            "W1.1/c51012/7000/c50912/700/b9c103/100",
            "W1.2/c61757/7000/c61057/700/b9c003/100",
            "W2.1/c67cf7/7000/c675f7/700/b9c523/100",
            "W2.2/cc8bb4/7000/cc84b4/700/b9c423/100",
            "W3.1/ca0701/7000/ca0000/700/b9cf43/100",
            "W3.2/c828e4/7000/c821e4/700/b9d043/100",
            "W4.1/f70000/7000/c40000/700/b9c323/100",
            "W4.2/f41558/7000/f40e57/700/b9c223/100",
            "W5.1/f20700/7000/f20000/700/b9cc83/100",
            "W5.2/ff0701/7000/ff0000/700/b9cd63/100",
            "W6.1/d10701/7000/d10000/700/b9d143/100",
            "W6.2/d16dc3/7000/d166c2/700/b9d243/100",
            "Cranky/f29dd2/5e00/f29712/6c0/b9bca3/100",
            "Cranky parallax/e7095e/36e0/eefc5d/240/b9bca3/100",
            "Candy/c01a41/6ee0/c01340/700/b9bac3/100",
            "Funky/f4a0fe/7000/f499fd/700/b9b983/100",
            "Title Trees/f0a88e/8000/f0a18e/700/b9b983/100",
            "Title sky/e7095e/4000/eefc5d/240/b9bca3/100",
            "Title splash screen/ef0700/7000/ef0000/700/b9b4a3/100",
            "Game over/c468aa/7000/f87728/700/b9b7e3/100",
            "Copyright/e40690/2000/e40450/240/b9c203/200",
            "File select/f1c987/2600/f1c2c7/5c0/b9d563/200",
            "Rareware logo (complete)/ed2cc4/1000/ed2944/380/b9b983/100",
            "Nintendo logo/e6c224/2880/e6bee4/340/b9bca3/100",
        };
        string current;
        public ImageImporter(ROM rom)
        {
            InitializeComponent();
            comboBox_imageInfo.Items.AddRange(imageInfo);
            comboBox_imageInfo.SelectedIndex = 0;
            this.rom = rom;
        }

        private void downloadImageConverterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Open the image converter page
            System.Diagnostics.Process.Start("https://www.romhacking.net/utilities/1553/");
        }

        private void button_load_Click(object sender, EventArgs e)
        {
            imageSizes = new List<string>();
            loadInfo_ImageImport();
            Clipboard.Clear();
            Clipboard.SetText("{" + string.Join(Environment.NewLine, imageSizes) + "}");

        }

        private void loadInfo_ImageImport()
        {
            string text = imageInfo[comboBox_imageInfo.SelectedIndex];
            string[] arr = text.Split('/');
            current = arr[0];
            var offsetTile = Convert.ToInt32(arr[1], 16);
            var sizeTile = Convert.ToInt32(arr[2], 16);
            var offsetTilemap = Convert.ToInt32(arr[3], 16);
            var sizeTilemap = Convert.ToInt32(arr[4], 16);
            var offsetPalette = Convert.ToInt32(arr[5], 16);
            var sizePalette = Convert.ToInt32(arr[6], 16);

            Bitmap bmp = rom.DisplayImage(offsetTile, sizeTile, offsetTilemap, sizeTilemap, offsetPalette, sizePalette);
            pictureBox_image.Image = bmp;

            int[] tm = rom.ReadSubIntArray(offsetTilemap, sizeTilemap, rom.rom.ToArray());
            tm = tm.Select(x => x & 0x3FF).ToArray();
            int highest = tm.Max();
            highest *= 0x20;
            highest += 0x20;
            highest = highest;
            string original = arr[0] + "/" + arr[1] + "/" + highest.ToString("X") + "/" + arr[3] + "/" + arr[4] + "/" + arr[5] + "/" + arr[6];

            original = "\"" + original + "\",";
            imageSizes.Add(original);

            button_importAll.Enabled = true;
        }

        private void comboBox_imageInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            button_importAll.Enabled = false;
        }

        private void button_importAll_Click(object sender, EventArgs e)
        {
            string text = imageInfo[comboBox_imageInfo.SelectedIndex];
            string[] arr = text.Split('/');
            current = arr[0];
            var offsetTile = Convert.ToInt32(arr[1], 16);
            var sizeTile = Convert.ToInt32(arr[2], 16);
            var offsetTilemap = Convert.ToInt32(arr[3], 16);
            var sizeTilemap = Convert.ToInt32(arr[4], 16);
            var offsetPalette = Convert.ToInt32(arr[5], 16);
            var sizePalette = Convert.ToInt32(arr[6], 16);

            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "BIN (*.bin)|*.bin";
            d.Title = "Select tiles file";

            if (d.ShowDialog() == DialogResult.OK)
            {
                byte[] tiles = System.IO.File.ReadAllBytes(d.FileName);
                if (tiles.Length > sizeTile)
                {
                    MessageBox.Show("Tiles file size is incorrect! Expected max size: " + sizeTile);
                    return;
                }
                d.Title = "Select tilemap file";
                if (d.ShowDialog() == DialogResult.OK)
                {
                    byte[] tilemap = System.IO.File.ReadAllBytes(d.FileName);
                    if (tilemap.Length > sizeTilemap)
                    {
                        MessageBox.Show("Tilemap file size is incorrect! Expected max size: " + sizeTilemap);
                        return;
                    }
                    d.Title = "Select palette file";
                    if (d.ShowDialog() == DialogResult.OK)
                    {
                        byte[] palette = System.IO.File.ReadAllBytes(d.FileName);

                        

                        rom.WriteArrToROM(tiles, offsetTile);
                        rom.WriteArrToROM(tilemap, offsetTilemap);
                        rom.WriteArrToROM(palette, offsetPalette);

                        MessageBox.Show("Import successful!");
                    }
                }

            }
        }
    }
}
