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
    public partial class BananaPatternEdit : Form
    {
        // POINTERS
        // b8d631
        // PATTERNS
        // b8d739-b8dd8a 651 bytes
        BananaPattern pattern;
        ROM rom;
        DKCLevel thisLevel;
        public BananaPatternEdit(ROM rom, DKCLevel thisLevel)
        {
            InitializeComponent();
            this.thisLevel = thisLevel;
            this.rom = rom;
            textBox_input.Focus();
            Global.bananaPatterns = null;
            thisLevel.ReadBananaPatternsFromROM();

            //listBox_bananaPatterns.Items.AddRange(CopyFirstOfEachUniqueProperty(thisLevel.bananaPatterns.ToArray(), e => e.value));
            listBox_bananaPatterns.Items.AddRange(Global.bananaPatterns.ToArray());
            listBox_bananaPatterns.SelectedIndex = 0;

            textBox_input.Focus();
        }
        static T[] CopyFirstOfEachUniqueProperty<T, TKey>(T[] originalArray, Func<T, TKey> propertySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            List<T> uniqueElements = new List<T>();

            foreach (var item in originalArray)
            {
                TKey key = propertySelector(item);
                if (!seenKeys.Contains(key))
                {
                    seenKeys.Add(key);
                    uniqueElements.Add(item);
                }
            }

            return uniqueElements.ToArray();
        }

        private void listBox_bananaPatterns_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkBox_quick.Checked)
            {
                var bananaPattern = (BananaPattern)listBox_bananaPatterns.SelectedItem;
                SetImage(bananaPattern.bmp);
                pattern = bananaPattern;
            }
        }

        private void SetImage(Bitmap bmp)
        {

            pictureBox_bananaPattern.Size = bmp.Size;
            //pictureBox_bananaPattern.Size = new Size(200,200);
            //if (pictureBox_bananaPattern.Image != null)
                //pictureBox_bananaPattern.Image.Dispose();
            pictureBox_bananaPattern.Image = bmp;
        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            // Height 0x10
            string txt = textBox_input.Text.ToUpper();
            int width = 0;
            foreach (var c in txt)
            {
                try
                {
                    if (c == ' ')
                    {
                        width++;
                    }
                    else
                    {
                        width += PixelFont.pixFont[c].Length + 1;
                    }
                }
                catch
                {
                    width++;
                }
            }
            List<int> newPix = new List<int>();
            //newPix.Add(width);
            //newPix.Add(0x10);
            foreach (var c in txt)
            {
                try
                {
                    if (c == ' ')
                    {
                        newPix.Add(0);
                    }
                    else
                    {
                        newPix.AddRange(PixelFont.pixFont[c]);
                        newPix.Add(0);
                    }
                }
                catch
                {
                    newPix.Add(0);
                }

            }
            var curr = (BananaPattern)listBox_bananaPatterns.SelectedItem;
            curr.bitPatterns = newPix;
            curr.bmp = thisLevel.ConstructBananaPatternWhole(newPix);
            curr.edited = true;
            SetImage(curr.bmp);
            List<byte> data = new List<byte>();
            curr.width = width;
            curr.height = 16;
            data.Add((byte)curr.width);
            data.Add((byte)curr.height);
            for (int i = 0; i < newPix.Count; i++)
            {
                var num = newPix[i];
                data.Add((byte)(num >> 0));
                data.Add((byte)(num >> 8));
            }
            curr.data = data;
                
        }

        private void button_write_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            int selected = listBox_bananaPatterns.SelectedIndex;

            List<BananaPattern> bananaPatterns = new List<BananaPattern>();
            WriteNewArray(bananaPatterns);
            int address = rom.BANANAPATTERNSTART + 5;
            foreach (var b in bananaPatterns)
            {
                address += b.data.Count;
                b.Write();
            }

            Global.bananaPatterns = null;
            thisLevel.ReadBananaPatternsFromROM();
            RefreshListbox(Global.bananaPatterns);

            listBox_bananaPatterns.SelectedIndex = selected;


            Cursor.Current = Cursors.Default;

            MessageBox.Show("Done");

        }
        private void RefreshListbox(List<BananaPattern> bananaPatterns)
        {
            listBox_bananaPatterns.Items.Clear();
            listBox_bananaPatterns.Items.AddRange(bananaPatterns.ToArray());
        }
        private void WriteNewArray(List<BananaPattern> bananaPatterns)
        {
            // Add single
            bananaPatterns.Add(Global.bananaPatterns[0]);
            // First  pointer
            int nextPointer = 0x10b;
            int currIndex = 1;
            int address = rom.BANANAPATTERNSTART + 5;
            rom.Write16(rom.BANANAPATTERNARRAYSTART + 0x102, 0x108);
            rom.Write16(rom.BANANAPATTERNARRAYSTART + 0x104, 0x108);


            for (int i = 0; i < Global.bananaPatterns.Count; i += 2)
            //for (int i = 0; i < 0x102; i += 2)
            {
                if (i <= 2)
                    continue;
                var curr = Global.bananaPatterns[currIndex++];

                if (nextPointer < rom.BANANAPATTERNEND - (rom.BANANAPATTERNARRAYSTART))
                {
                    rom.Write16(rom.BANANAPATTERNARRAYSTART + i, nextPointer);
                    curr.addresspointer = nextPointer;
                    nextPointer += curr.data.Count;
                    bananaPatterns.Add(curr);
                }
                else
                {
                    rom.Write16(rom.BANANAPATTERNARRAYSTART + i, 0x108);
                    bananaPatterns.Add(Global.bananaPatterns[0]);

                }

            }
        }

        private void button_copy_Click(object sender, EventArgs e)
        {
            var bananaPatternIndex = listBox_bananaPatterns.SelectedIndex;

            Global.bananaPatterns[bananaPatternIndex] = pattern;
            RefreshListbox(Global.bananaPatterns);
            SetImage(pattern.bmp);
        }

        private void button_exportAll_Click(object sender, EventArgs e)
        {
            var arr = rom.ReadSubArray(rom.BANANAPATTERNARRAYSTART, rom.BANANAPATTERNEND - rom.BANANAPATTERNARRAYSTART, rom.rom.ToArray());
            Global.SaveArray(arr, "Banana patterns");
        }

        private void button_importAll_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            int selected = listBox_bananaPatterns.SelectedIndex;
            
            var arr = Global.LoadArray("Banana patterns");
            rom.WriteArrToROM(arr, rom.BANANAPATTERNARRAYSTART);
            RefreshBananaPatterns();

            listBox_bananaPatterns.SelectedIndex = selected;


            Cursor.Current = Cursors.Default;

        }

        private void RefreshBananaPatterns()
        {
            Global.bananaPatterns = null;
            thisLevel.ReadBananaPatternsFromROM();
            RefreshListbox(Global.bananaPatterns);
        }

        private void button_exportSingle_Click(object sender, EventArgs e)
        {
            var curr = (BananaPattern)listBox_bananaPatterns.SelectedItem;
            string str = "";
            var arr = curr.data.Select(l => l.ToString("x")).ToArray();
            str = string.Join(",", arr);
            Clipboard.Clear();
            Clipboard.SetText(str);
            MessageBox.Show("Set to clipboard!");  
        }

        private void button_importSingle_Click(object sender, EventArgs e)
        {
            string str = Clipboard.GetText();
            var arr = str.Split(',');
            List<byte> data = arr.Select(el => (byte)Convert.ToInt32(el, 16)).ToList();
            var curr = (BananaPattern)listBox_bananaPatterns.SelectedItem;
            curr.data = data;
            button_write_Click(0, new EventArgs());

        }
    }
}
