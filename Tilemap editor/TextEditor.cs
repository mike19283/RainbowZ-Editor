using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    #region Text
    public partial class TextEditor : Form
    {
        ROM rom;
        Dictionary<int, List<TextBlock>> textBlocks = new Dictionary<int, List<TextBlock>>();
        Dictionary<int, string> textArrayNames = new Dictionary<int, string>()
        {
            [0xc4] = "Cranky Opening A",
            [0x30] = "Cranky Grandpa Rants",
            [0x184] = "Cranky Level Tips",
            [0x244] = "Cranky Animal/Game Mechanics tips",
            [0x2c4] = "Cranky Farewell",
            [0x144] = "Cranky Opening B",
            [0x354] = "Candy Opening ",
            [0x344] = "Candy Random",
            [0x36c] = "Funky Opening",
            [0x374] = "Funky Random",
            [0x384] = "Funky DK Only",
            [0x388] = "Funky Diddy Only",
            [0x3a8] = "Cranky Closing",
        };
        Dictionary<int, int> textArrayPointerAndSizes = new Dictionary<int, int>()
        {
            [0xc4] = 0x40,
            [0x30] = 0x4a,
            [0x184] = 0x60,
            [0x244] = 0x40,
            [0x2c4] = 0x40,
            [0x144] = 0x20,
            [0x354] = 0x4,
            [0x344] = 0x10,
            [0x36c] = 0x8,
            [0x374] = 0x10,
            [0x384] = 0x4,
            [0x388] = 0x4,
            [0x3a8] = 0x20,
        };
        
        public TextEditor(ROM rom)
        {
            InitializeComponent();
            this.rom = rom;
            Cursor.Current = Cursors.WaitCursor;

            tabControl_text.SelectedIndex = 0;
            tabControl_text_SelectedIndexChanged(0, new EventArgs());

            AddGlobalHotkeyToAll(this);
            Cursor.Current = Cursors.Default;

            //a2, f0
            if (rom.Read8(0x80eecf) == 0xf0)
            {
                button_testThis.BackColor = Color.Transparent;
            }
            else
            {
                button_testThis.BackColor = Color.Violet;
                int p = rom.Read16(0x80eecf + 1);
                button_testThis.Text = p.ToString("X4");

            }

        }

        private void TextEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void listBox_tablePointers_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox_tablePointers.SelectedIndex;
            var keys = textArrayNames.Keys.ToArray();
            int indexInt = keys[index];

            listBox_textPointers.Items.Clear();
            listBox_textPointers.Items.AddRange(textBlocks[indexInt].ToArray());
            listBox_textPointers.SelectedIndex = 0;
        }

        private void listBox_textPointers_SelectedIndexChanged(object sender, EventArgs e)
        {
            var tb = (TextBlock)listBox_textPointers.SelectedItem;
            richTextBox_preview.Text = tb.str;

            string str = richTextBox_preview.Text;
            var arr = rom.GetByteArrayFromTextBlock(str);

        }
        private void KFTextInit()
        {
            textBlocks = new Dictionary<int, List<TextBlock>>();
            var d = rom.rom.ToArray();
            foreach (var kvp in textArrayPointerAndSizes)
            {
                var key = kvp.Key;
                var value = kvp.Value;
                List<TextBlock> tbs = new List<TextBlock>();
                var pointers = rom.ReadSubIntArray(0x3c0000 | key, value, d);
                foreach (var pointer in pointers)
                {
                    TextBlock textBlock = new TextBlock(rom, pointer, 0xbc, d);
                    tbs.Add(textBlock);
                }
                textBlocks[key] = tbs;
            }
            string[] pointerArr = textBlocks.Select(e => textArrayNames[e.Key]).ToArray();
            listBox_tablePointers.Items.Clear();
            listBox_tablePointers.Items.AddRange(pointerArr);

            listBox_tablePointers.SelectedIndex = 0;
            //listBox_textPointers.SelectedIndex = 0;

        }

        private void tabControl_text_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl_text.SelectedIndex)
            {
                case 0:
                    KFTextInit();
                    break;
                case 1:
                    StageTextRefresh();
                    break;
                case 2:
                    CreditsInit();
                    break;
                default:
                    break;
            }
        }


        private void button_master_Click(object sender, EventArgs e)
        {
            switch (tabControl_text.SelectedIndex)
            {
                case 1:
                    button_apply_Click(sender, e);
                    break;
                default:
                    break;
            }

        }
        private void AddGlobalHotkeyToAll(Control ctrl)
        {
            ctrl.KeyDown += new System.Windows.Forms.KeyEventHandler(GlobalHotkey);
            foreach (Control child in ctrl.Controls)
            {
                AddGlobalHotkeyToAll(child);
            }

        }
        private void GlobalHotkey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_master_Click(sender, e);
            }
        }

        private void button_kfTextApply_Click(object sender, EventArgs e)
        {
            int tableIndex = listBox_tablePointers.SelectedIndex;
            int textIndex = listBox_textPointers.SelectedIndex;

            string str = richTextBox_preview.Text;
            var arr = rom.GetByteArrayFromTextBlock(str);
            TextBlock tb = (TextBlock)listBox_textPointers.SelectedItem;
            if (arr == null)
            {
                MessageBox.Show("A line is too long");
                return;
            }
            if (tb.ogSize != 0 && arr.Length > tb.ogSize)
            {
                //if (MessageBox.Show("Size longer than original. Continue?", "WARNING", MessageBoxButtons.YesNo) == DialogResult.No)
                //    return;
            }
            rom.WriteArrToROM(arr, tb.address);
            tb.str = str;



            if (checkBox_refreshAlways.Checked)
                KFTextInit();
            listBox_tablePointers.SelectedIndex = tableIndex;
            listBox_textPointers.SelectedIndex = textIndex;

            //MessageBox.Show("Done");
        }

        private void WriteAllTextPointers()
        {
            // Write all text pointers to array
            string tablePointerString = listBox_tablePointers.SelectedItem.ToString();
            int index = listBox_tablePointers.SelectedIndex;
            var keys = textArrayNames.Keys.ToArray();
            int indexInt = keys[index];
            int pointer = GetKeyFromValue(textArrayNames, tablePointerString);

            TextBlock[] tbArr = new TextBlock[textArrayPointerAndSizes[pointer] / 2];
            listBox_textPointers.Items.CopyTo(tbArr, 0);
            var arrOfInts = tbArr.Select(el => el.pointer).ToArray();
            rom.WriteArrOfIntsToROM(arrOfInts, 0xfc0000 + pointer);
        }

        private void button_export_kfText_Click(object sender, EventArgs e)
        {
            var arr = rom.ReadSubArray(0xbc0000, 0x5837, rom.rom.ToArray());
            Global.SaveArray(arr, "Kong Family Text");
            
        }

        private void button_import_kfText_Click(object sender, EventArgs e)
        {
            var arr = Global.LoadArray("Kong Family Text");
            if (arr != null)
            {
                rom.WriteArrToROM(arr, 0xbc0000);
                KFTextInit();
            }
        }

        private void button_resetTest_Click(object sender, EventArgs e)
        {
            byte[] og = new byte[] { 0xf0, 0x07, 0xaa };
            rom.WriteArrToROM(og, 0x80eecf);
            button_testThis.BackColor = Color.Transparent;
            button_testThis.Text = "Test Text";
        }

        private void button_testThis_Click(object sender, EventArgs e)
        {
            rom.Write8(0x80eecf + 0, 0xa2);
            var tb = (TextBlock)listBox_textPointers.SelectedItem;
            rom.Write16(0x80eecf + 1, tb.pointer);
            button_testThis.BackColor = Color.Violet;
            button_testThis.Text = tb.pointer.ToString("X4");

        }

        private void button_replaceAll_Click(object sender, EventArgs e)
        {
            string toReplace = textBox_toReplace.Text;
            string toReplaceWith = textBox_toReplaceWith.Text;
            if (toReplace.Length != toReplaceWith.Length)
            {
                MessageBox.Show("Sizes don't match up.");
                return;
            }
            int start = 0xbc03c8;
            int end = 0xbc35c8;
            byte[] toReplaceBytes = Encoding.ASCII.GetBytes(toReplace);
            byte[] toReplaceWithBytes = Encoding.ASCII.GetBytes(toReplaceWith);
            byte[] toReplaceBytesEnd = Encoding.ASCII.GetBytes(toReplace);
            byte[] toReplaceWithBytesEnd = Encoding.ASCII.GetBytes(toReplaceWith);
            toReplaceBytesEnd[toReplaceBytesEnd.Length - 1] |= 0x80;
            toReplaceWithBytesEnd[toReplaceWithBytesEnd.Length - 1] |= 0x80;
            byte[] arr = rom.ReadSubArray(start, end - start, rom.rom.ToArray());
            int length = toReplace.Length;
            for (int i = 0; i < arr.Length; i++)
            {
                byte[] temp = arr.Skip(i).Take(length).ToArray();
                if (toReplaceBytes.SequenceEqual(temp))
                {
                    rom.WriteArrToROM(toReplaceWithBytes, start + i);
                }
                if (toReplaceBytesEnd.SequenceEqual(temp))
                {
                    rom.WriteArrToROM(toReplaceWithBytesEnd, start + i);
                }


            }
            MessageBox.Show("Done.");
            tabControl_text.SelectedIndex = 0;
            tabControl_text_SelectedIndexChanged(0, new EventArgs());
        }

        private void listBox_textPointers_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ChangeTextPointer();
            }
        }

        private void ChangeTextPointer()
        {
            int tableIndex = listBox_tablePointers.SelectedIndex;
            int textIndex = listBox_textPointers.SelectedIndex;
            TextBlock curr = (TextBlock)listBox_textPointers.SelectedItem;
            int pointer = curr.pointer;
            //int newPtr = Prompt.NumberInput("Enter in a new pointer", pointer, true);
            int newPtr = Prompt.NumberInput("Enter in a new pointer", 0, true);
            if (newPtr != -1)
            {
                int newAddress = 0xfc0000 + newPtr;
                curr.pointer = newPtr;
                curr.address = newAddress;

                int index = listBox_tablePointers.SelectedIndex;
                var keys = textArrayNames.Keys.ToArray();
                int indexInt = keys[index];

                listBox_textPointers.Items.Clear();
                var arrtextBlocks = textBlocks[indexInt];
                listBox_textPointers.Items.AddRange(arrtextBlocks.ToArray());
                WriteAllTextPointers();
                string str = richTextBox_preview.Text;

                KFTextInit();
                listBox_tablePointers.SelectedIndex = tableIndex;
                listBox_textPointers.SelectedIndex = textIndex;
                richTextBox_preview.Text = str;
            }
        }

        private TKey GetKeyFromValue<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TValue value)
        {
            // Use LINQ to find the first key associated with the specified value
            var foundKey = dictionary.FirstOrDefault(x => x.Value.Equals(value)).Key;

            return foundKey;
        }

        private void button_kfRefresh_Click(object sender, EventArgs e)
        {
            KFTextInit();
        }

        private void button_kfResetOG_Click(object sender, EventArgs e)
        {
            var og = File.ReadAllBytes("bins/bank fc.bin");
            rom.WriteArrToROM(og, 0xfc0000);
            KFTextInit();
        }

        private void listBox_textPointers_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ChangeTextPointer();
            }

        }

        private void button_mirrorAllKF_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            List<int> seen = new List<int>();

            // Bank fc
            var pointers = textArrayPointerAndSizes.Keys.ToArray();
            var sizes = textArrayPointerAndSizes.Values.ToArray();

            for (int i = 0; i < pointers.Length; i++)
            {
                for (int j = 0; j < sizes[i]; j += 2)
                {
                    int addr = 0xfc0000 + pointers[i] + j;
                    int address = rom.Read16(addr) + 0xfc0000;
                    if (!seen.Contains(address))
                    {
                        seen.Add(address);
                        while (rom.Read8(address) != 0)
                        {
                            rom.ReverseTextUntilNewline(ref address);
                        }
                    }
                }
            }
            Cursor.Current = Cursors.Default;
        }

    }

    #endregion
    public class TextBlock
    {
        public int pointer;
        public string str;
        public int address;
        public int size;
        public int ogSize;

        public TextBlock (ROM rom, int pointer, int textBank, byte[] d)
        {            this.pointer = pointer;
            address = (textBank << 16) | pointer;
            var arr = rom.ReadSubArray(address, 0x100, d);

            str = rom.GetTextBlock(arr);
            var arrStr = rom.GetByteArrayFromTextBlockOG(str);
            size = arrStr.Length;

            try
            {
                var og = File.ReadAllBytes("bins/bank fc.bin");
                int s = 0;
                for (; og[pointer + s] != 0; s++) { }
                ogSize = s + 1;
            }
            catch { }

        }
        public override string ToString()
        {
            return $"{pointer.ToString("X")} - {(pointer + size - 1).ToString("X")}";
        }
    }
}
