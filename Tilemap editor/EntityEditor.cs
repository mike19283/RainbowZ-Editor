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
    public partial class EntityEditor : Form
    {
        string filePath = "C:\\Users\\mikem\\OneDrive\\TASwork\\DKSE\\Level work\\Entities\\Entity Edit\\EntityEdit.txt";
        ROM rom;
        static byte[] paramCountLut = new byte[] {
            0, 1, 1, 0, // 0-3
            0, 0, 0, 0, // 4-7
            1, 0, 0, 0, // 8-b
            0, 0, 1, 2, // c-f
            2, 1, 2, 0, // 10-13
            3, 1, 1, 1 // 14-17
        };
        NumericUpDown[] value;
        List<EntityKeyValue> entityKeyValues;
        Dictionary<int, EntityKeyValue> fullEntityKeyValues;
        int pointer;
        List<string> history = new List<string>();
        Dictionary<int, double> slope = new Dictionary<int, double>()
        {
            [0x0] = 270.0,
            [0x1] = 247.5,
            [0x2] = 225,
            [0x3] = 202.5,
            [0x4] = 180,
            [0x5] = 157.5,
            [0x6] = 135,
            [0x7] = 112.5,
            [0x8] = 90,
            [0x9] = 67.5,
            [0xa] = 45,
            [0xb] = 22.5,
            [0xc] = 0,
            [0xd] = 337.5,
            [0xe] = 315,
            [0xf] = 292.5,
        };
        Dictionary<int, int> xPositions = new Dictionary<int, int>()
        {
            [0x0] = 0,
            [0x1] = -4,
            [0x2] = -8,
            [0x3] = -12,
            [0x4] = -16,
            [0x5] = -12,
            [0x6] = -8,
            [0x7] = -4,
            [0x8] = 0,
            [0x9] = 4,
            [0xa] = 8,
            [0xb] = 12,
            [0xc] = 16,
            [0xd] = 12,
            [0xe] = 8,
            [0xf] = 4,
        };
        Dictionary<int, int> yPositions = new Dictionary<int, int>()
        {
            [0x0] = -16,
            [0x1] = -12,
            [0x2] = -8,
            [0x3] = -4,
            [0x4] = 0,
            [0x5] = 4,
            [0x6] = 8,
            [0x7] = 12,
            [0x8] = 16,
            [0x9] = 12,
            [0xa] = 8,
            [0xb] = 4,
            [0xc] = 0,
            [0xd] = -4,
            [0xe] = -8,
            [0xf] = -12,
        };
        Font drawFont = new Font("Arial", 14);
        SolidBrush drawBrush = new SolidBrush(Color.Gold);
        int drawX = 3;
        int drawY = 10;
        StringFormat drawFormat = new StringFormat();
        public int[] wram = new int[0x10000];


        public EntityEditor(ROM rom, int point)
        {
            InitializeComponent();
            EntityEditorInit(rom, point);
        }

        private void EntityEditorInit(ROM rom, int point)
        {
            numericUpDown_pointer.Value = point;
            this.rom = rom;
            value = new NumericUpDown[]
            {
                numericUpDown_value1,
                numericUpDown_value2,
                numericUpDown_value3,
            };
            button_apply.Visible = false;
            fullEntityKeyValues = rom.GetEntityKeyValue((int)numericUpDown_pointer.Value);

            button_search_Click(0, new EventArgs());
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            wram = new int[0x10000];
            fullEntityKeyValues = rom.GetEntityKeyValue((int)numericUpDown_pointer.Value);
            pictureBox_entity.Image = (GetSprite());
            button_apply.Visible = true;
            entityKeyValues = new List<EntityKeyValue>();
            int pointer = (int)numericUpDown_pointer.Value;
            string str = pointer.ToString("X");


            int offset = 0xb50000 | pointer;
            

            offset &= 0xffff;
            
            if (offset > 0x8000)
            {
                offset |= 0xb50000;
            }
            else
            {
                //0xbbb154 - scripts start
                int tempPointer = pointer * 4;
                offset = (int)rom.Read24(tempPointer + 0xbae0a7);
                //return new List<string>();
            }


            int times = 0;

            try
            {
                while (true)
                {
                    // To avoid infinite loops
                    if (times++ > 100)
                    {
                        throw new Exception("Timed out. Custom");
                    }
                    int mod = 0;
                    int key = rom.Read16(offset + mod);
                    mod += 2;
                    EntityKeyValue ekv = new EntityKeyValue(key, offset);
                    if (key >= 0x8000)
                    {
                        int commandIndex = key >> 8;
                        commandIndex &= 0x7f;
                        var @params = paramCountLut[commandIndex];
                        while (@params-- > 0)
                        {
                            ekv.values.Add(rom.Read16(offset + mod));
                            mod += 2;
                        }
                    }
                    else
                    {
                        ekv.values.Add(rom.Read16(offset + mod));
                        mod += 2;
                    }
                    offset += mod;
                    // Finally add to our list
                    entityKeyValues.Add(ekv);
                    if (key == 0x8000)
                    {
                        break;
                    }
                }

                listBox_initCodes.Items.Clear();
                listBox_initCodes.Items.AddRange(entityKeyValues.ToArray());
                listBox_initCodes.SelectedIndex = 0;

                if (!history.Contains(str))
                {
                    AddToHistory(str);
                }

            }
            catch (Exception ex)
            {
                numericUpDown_pointer.Value = this.pointer;
                MessageBox.Show($"{ex.Message}\n Error. Did you enter in a bad pointer?");
            }
            pointer = (int)numericUpDown_pointer.Value;
            listBox_history.SelectedIndex = 0;


        }
        private Bitmap SetupGraphic()
        {
            Bitmap bmp = new Bitmap(256, 256);
            if (!(fullEntityKeyValues.ContainsKey(0x8100) && fullEntityKeyValues.ContainsKey(0x8800)))
            {
                return bmp;
            }
            var palette = rom.ReadPalette(0xbc0000 | fullEntityKeyValues[0x8800].values[0])[0];

            int index = rom.GetSpriteIndex(fullEntityKeyValues[0x8100].values[0]);
            try
            {
                bmp = rom.ReadFromSpriteHeader(index, palette);
                //
                if (fullEntityKeyValues[0xd45].values[0] == 0x38)
                {
                    if ((fullEntityKeyValues[0x145d].values[0]  & 0x4) == 0)
                    {
                        //1b88
                        bmp = rom.ReadFromSpriteHeader(0x1b88, palette);

                    }

                    bmp = DrawCannonDirections(bmp);
                }

                //
                if ((fullEntityKeyValues[0x9700].values[0] & 0x4000) > 0)
                {
                    bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
                }
                if ((fullEntityKeyValues[0x9700].values[0] & 0x8000) > 0)
                {
                    bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
                }
            }
            catch
            {
            }
            return bmp;

        }
        private Bitmap GetSprite ()
        {
            return SetupGraphic();
        }

        private Bitmap DrawCannonDirections(Bitmap bmp)
        {
            var palette = rom.ReadPalette(0xbc0000 | fullEntityKeyValues[0x8800].values[0])[0];
            var z = fullEntityKeyValues;
            int d = z[0x14c5].values[0] & 0xf0;
            d >>= 3;
            int directionGFX = rom.Read16((z[0x145d].values[0] & 4) > 0 ? 0xbed9ae + d : 0xbed9ce + d);
            bmp = rom.ReadFromSpriteHeader(directionGFX, palette);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                int inDirection = (z[0x14c5].values[0] & 0xf0) >> 4;
                int outDirection = (z[0x14c5].values[0] & 0xf000) >> 12;
                double inX = 5 * xPositions[inDirection] + 0x80;
                double inY = -5 * yPositions[inDirection] + 0x80;
                double outX = 5 * xPositions[outDirection] + 0x80;
                double outY = -5 * yPositions[outDirection] + 0x80;
                double slope;
                try
                {
                    slope = (inY - outY) / (inX - outX);

                }
                catch (Exception ex)
                {
                    slope = 0;
                }
                var inPen = new Pen(Color.Red, 4.0f);
                var outPen = new Pen(Color.Green, 2.0f);
                var inPoint = new Point((int)inX, (int)inY);
                var outPoint = new Point((int)outX, (int)outY);
                var origin = new Point(0x80, 0x80);
                //g.DrawLine(inPen, origin, inPoint);
                g.DrawLine(outPen, origin, outPoint);

                // In line
                // Y intercept = 0
                g.DrawString("[145d] = " + z[0x145d].values[0].ToString("X4"), drawFont, drawBrush, drawX + 0, drawY + 0);
                g.DrawString("[14c5] = " + z[0x14c5].values[0].ToString("X4"), drawFont, drawBrush, drawX + 0, drawY + 40);
                g.DrawString("[f25] = " + z[0xf25].values[0].ToString("X4"), drawFont, drawBrush, drawX + 0, drawY + 80);
                g.DrawString("[ff5] Speed, hi = " + z[0xff5].values[0].ToString("X4"), drawFont, drawBrush, drawX + 0, drawY + 120);
                g.DrawString("[fc1] Duration = " + z[0xfc1].values[0].ToString("X4"), drawFont, drawBrush, drawX + 0, drawY + 160);
            }
            return bmp;
        }


        private void listBox_initCodes_SelectedIndexChanged(object sender, EventArgs e)
        {
            EntityKeyValue ekv = (EntityKeyValue)listBox_initCodes.SelectedItem;
            numericUpDown_key.Value = ekv.key;
            label_address.Text = ekv.address.ToString("X6");

            for (int i = 0; i < 3; i++)
            {
                if (i < ekv.values.Count)
                {
                    value[i].Enabled = true;
                    value[i].Value = ekv.values[i];
                }
                else
                {
                    value[i].Enabled = false;
                    value[i].Value = 0;

                }
            }

        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            if (tabControl_type.SelectedIndex == 1)
            {
                button_writeToken_Click(0, e);
                return;
            }
            int selection = listBox_initCodes.SelectedIndex;
            var ekv = (EntityKeyValue)listBox_initCodes.SelectedItem;
            int mod = 0;
            rom.Write16(ekv.address + mod, (int)numericUpDown_key.Value);
            mod += 2;
            for (int i = 0; i < ekv.values.Count; i++)
            {
                rom.Write16(ekv.address + mod, (int)value[i].Value);
                ekv.values[i] = (int)value[i].Value;
                mod += 2;
            }
            if (Global.mod)
            {

                var file = File.ReadAllLines(filePath).ToList();
                string thisAddress = $"\t//{((int)(numericUpDown_pointer.Value)).ToString("X")}";
                DeleteIfRepeat(file, thisAddress);
                file.Add(thisAddress);
                file.Add($"\t.addr 0x{ekv.address.ToString("X")}");
                file.Add($"\t.data16\t0x{ekv.key.ToString("X4")}");
                foreach (var value in ekv.values)
                {
                    file.Add($"\t.data16\t0x{value.ToString("X4")}");
                }
                file.Add("");
                File.WriteAllLines(filePath, file.ToArray());
            }

            button_search_Click(0, new EventArgs());
            listBox_initCodes.SelectedIndex = selection;
            
        }

        private void DeleteIfRepeat(List<string> file, string thisAddress)
        {
            int addrIndex = file.IndexOf(thisAddress);
            if (addrIndex != -1)
            {
                do
                {
                    file.RemoveAt(addrIndex);
                } while (addrIndex < file.Count && !file[addrIndex].Contains("//"));
            }
        }

        private void numericUpDown_pointer_ValueChanged(object sender, EventArgs e)
        {
            //button_apply.Visible = false;
        }

        private void listBox_initCodes_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var selected = (EntityKeyValue)listBox_initCodes.SelectedItem;
            switch (selected.key)
            {
                case 0x8100:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x8200:
                    pointer = (int)numericUpDown_pointer.Value;
                    numericUpDown_pointer.Value = selected.values[0];
                    button_search_Click(0, new EventArgs());
                    break;
                case 0x8300:
                    MessageBox.Show("00 83: Subroutine branches to \"end object data\" code (unused)");
                    break;
                case 0x8400:
                    MessageBox.Show("00 84: No horizontal or vertical flip (unused)");
                    break;
                case 0x8500:
                    MessageBox.Show("00 85: Set horizontal flip (unused)");
                    break;
                case 0x8600:
                    MessageBox.Show("00 86: Set vertical flip (unused)");
                    break;
                case 0x8700:
                    MessageBox.Show("00 87: Set horizontal and vertical flip (unused)");
                    break;
                case 0x8800:
                    var pEdit = new Palette_Editor(rom, rom.sd, selected.values[0], false);
                    pEdit.ClickGetPalette();
                    pEdit.ShowDialog();
                    break;
                case 0x8900:
                    MessageBox.Show("00 89: Set priority equal to 0 (unused)");
                    break;
                case 0x8a00:
                    MessageBox.Show("00 8A: Set priority equal to 1 (unused)");
                    break;
                case 0x8b00:
                    MessageBox.Show("00 8B: Set priority equal to 2 (unused)");
                    break;
                case 0x8c00:
                    MessageBox.Show("00 8C: Set priority equal to 3 (unused)");
                    break;
                case 0x8d00:
                    MessageBox.Show("00 8D: Starting kong animation (no param?) (unused)");
                    break;
                case 0x8e00:
                    MessageBox.Show("00 8E ff FF: Orientation/Priority");
                    break;
                case 0x8f00:
                    EntityEditor8fEdit ee8f = new EntityEditor8fEdit(selected.values[0], selected.values[1]);
                    if (ee8f.ShowDialog() == DialogResult.OK)
                    {
                        numericUpDown_value1.Value = ee8f.x;
                        numericUpDown_value2.Value = ee8f.y;
                        button_apply_Click(0, e);
                    }
                    break;
                case 0x9000:
                    MessageBox.Show("00 90 kk KK vv VV: Set an attribute based on the direction the parent is facing, used by six objects");
                    break;
                case 0x9100:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9200:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9300:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9400:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9500:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9600:
                    MessageBox.Show("Not implemented yet");
                    break;
                case 0x9700:
                    EntityEditor97Options ee97 = new EntityEditor97Options(selected.values[0]);
                    if (ee97.ShowDialog() == DialogResult.OK)
                    {
                        numericUpDown_value1.Value = ee97.oamAttr;
                        button_apply_Click(0, e);
                    }
                    break;
                case 0x8000:
                    return;
                default:
                    if (selected.values[0] < 0x8000)
                    {
                        MessageBox.Show("Error. Invalid");
                        return;
                    }

                    pointer = (int)numericUpDown_pointer.Value;
                    
                    numericUpDown_pointer.Value = selected.values[0];
                    button_search_Click(0, new EventArgs());
                    break;
            }
        }

        private void listBox_initCodes_MouseDown(object sender, MouseEventArgs e)
        {
            if (((MouseEventArgs)e).Button == MouseButtons.Right)
            {
                listBox_initCodes_MouseDoubleClick(0, new MouseEventArgs(MouseButtons.Left,0,0,0,0));
            }

        }

        void AddToHistory(string str)
        {
            history.Insert(0, str);
            listBox_history.Items.Clear();
            listBox_history.Items.AddRange(history.ToArray());
        }

        private void listBox_history_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox_history_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int pointer = Convert.ToInt32(listBox_history.SelectedItem.ToString(), 16);
            numericUpDown_pointer.Value = pointer;
            button_search_Click(0, new EventArgs());
        }
        public void MoveEntity (int x,int y)
        {

        }

        private void listBox_history_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                listBox_history_MouseDoubleClick(0, new MouseEventArgs(MouseButtons.Left, 0, 0, 0, 0));
            }
        }

        private void numericUpDown_key_ValueChanged(object sender, EventArgs e)
        {
            return;
            for (int i = 0; i < 3; i++)
            {
                value[i].Enabled = false;
            }
            var val = (int)numericUpDown_key.Value;
            val >>= 8;
            val -= 0x80;
            val = paramCountLut[val];
            for (int i =  0; i < val; i++)
            {
                value[i].Enabled = true;
            }
        }

        private void button_3e_Click(object sender, EventArgs e)
        {
            try
            {
                int s = (int)numericUpDown_value1.Value;
                ExitSelect exitSelect = new ExitSelect(rom, s);
                if (exitSelect.ShowDialog() == DialogResult.OK)
                {
                    numericUpDown_value1.Value = exitSelect.selection;
                }
                //numericUpDown_value1
            }
            catch
            {
                MessageBox.Show("Not valid $3e value.");
            }
        }

        private void tabControl_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl_type.SelectedIndex)
            {
                case 1:
                    TokenInit();
                    break;
                default:
                    EntityEditorInit(rom, (int)numericUpDown_pointer.Value);
                    break;
            }

        }

        private void tabControl_type_Click(object sender, EventArgs e)
        {

        }

    }
    public class EntityKeyValue
    {
        public int key;
        public List<int> values;
        public int address;
        private Dictionary<int, string> keyNames = new Dictionary<int, string>()
        {
            [0xe89] = "X Speed",
            [0xef1] = "Y Speed",
            [0xf25] = "X Speed Limit",
        };


        public EntityKeyValue(int key, int address)
        {
            this.key = key;
            this.address = address;
            this.values = new List<int>();
        }
        public override string ToString()
        {
            string local = key.ToString("X4");
            string @return = $"[{local}]";
            if (key >= 0x8000)
                @return += "*";
            if (keyNames.ContainsKey(key))
            {
                //@return = $"[{keyNames[key]}/{local}]";
            }
            foreach (var value in values)
            {
                @return += $", {value.ToString("X4")}";
            }
            return @return;
        }


    }
}
