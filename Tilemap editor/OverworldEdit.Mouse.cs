using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class OverworldEdit
    {
        int freq;
        int freqAmount = 5;
        bool mouseDown;
        Level heldLvl;
        Level dupeLvl;

        private void pictureBox_mapPreview_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !mouseDown)
            {
                var sub = allLevels.Where(el => el.zPos == comboBox_overworld.SelectedIndex);
                foreach (var level in sub)
                {
                    if (level.IsMouseInBounds(e.X,e.Y) != null)
                    {
                        heldLvl = level;
                        dupeLvl = heldLvl.Clone(heldLvl);
                        UpdateLvlData();
                        mouseDown = true;
                        freq = freqAmount;
                        for (int i = 0; i < listBox_paths.Items.Count; i++)
                        {
                            var path = (StagePath)listBox_paths.Items[i];
                            if (path.start.levelCode == heldLvl.levelCode)
                            {
                                listBox_paths.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }
            }

        }

        private void UpdateLvlData()
        {
            numericUpDown_3e.Value = heldLvl.levelCode;
        }

        private void pictureBox_mapPreview_MouseLeave(object sender, EventArgs e)
        {
            if (mouseDown)
            {
                mouseDown = false;
                heldLvl.CopyLevel(dupeLvl);

            }
        }

        private void pictureBox_mapPreview_MouseMove(object sender, MouseEventArgs e)
        {
            if (CursorInBounds(e.X, e.Y))
            {
                if (!mouseDown)
                {
                    if (OverlappingHoverOverworld(e.X, e.Y))
                        Cursor.Current = Cursors.Hand;
                    else
                        Cursor.Current = Cursors.Default;
                }
                else
                {
                    if (freq-- == 0)
                    {
                        freq = freqAmount;
                        heldLvl.SetCoords(e.X, e.Y);
                        DrawImage();
                    }
                }
            }
            else
            {
                mouseDown = false;
                heldLvl.CopyLevel(dupeLvl);
                DrawImage();
            }
        }

        private void pictureBox_mapPreview_MouseUp(object sender, MouseEventArgs e)
        {
            if (mouseDown && CursorInBounds(e.X,e.Y))
            {
                heldLvl.xPos = e.X;
                heldLvl.yPos = 0x100 - e.Y;
                DrawImage();

                //heldLvl.WriteLocation();
            }
            mouseDown = false;
        }
        public bool CursorInBounds(int x, int y)
        {
            if (x < 0 || y < 0 ||
                x > pictureBox_mapPreview.Image.Width ||
                y > pictureBox_mapPreview.Image.Height)
            {
                return false;
            }
            return true;
        }
        public bool OverlappingHoverOverworld(int x, int y)
        {
            bool overlapping = false;
            var sub = allLevels.Where(el => el.zPos == comboBox_overworld.SelectedIndex);
            foreach (var lvl in sub)
            {
                if (lvl.IsMouseInBounds(x, y) != null)
                {
                    overlapping = true;
                    break;
                }
            }
            return overlapping;
        }
        private void button_write_Click(object sender, EventArgs e)
        {
            if (paths.Count > 0x3b)
            {
                MessageBox.Show("Too many paths to fit in ROM");
                return;
            }

            // Read assumed to full
            rom.Write24(0xbcba5d + 1, rom.LINKTABLEA + 0);
            rom.Write24(0xbcba45 + 1, rom.LINKTABLEA + 1);
            rom.Write24(0xbcba4d + 1, rom.LINKTABLEA + 2);

            foreach (var level in allLevels)
            {
                level.WriteLocation();
            }

            // Header 26 bytes
            //184 bytes free. (paths)
            // header 13 * 2 bytes each
            WritePathDisplayArray();
            //105 bytes free. (heads)
            // lvls 33 + 1 reptile
            // bosses 6
            // kf 18
            // worlds 8 //66
            // header 13 * 2 bytes each
            // terminators 13 //105
            
            WriteHeadsDisplayArray();

            WriteToLinkTableA();

        }

        private void WriteToLinkTableA()
        {
            var arr = new List<byte>();
            if (paths.Count > 0x3b)
            {
                MessageBox.Show("Too many paths to fit in ROM");
                return;
            }
            foreach (var path in paths)
            {
                arr.Add((byte)path.clear.levelCode);
                arr.Add((byte)path.start.levelCode);
                arr.Add((byte)path.end.levelCode);
            }
            rom.WriteArrToROM(arr.ToArray(), rom.LINKTABLEA);
            button_reloadROM_Click(0, new EventArgs());
        }

        private void WriteHeadsDisplayArray()
        {
            if (paths.Count > 0x3b)
            {
                MessageBox.Show("Too many paths to fit in ROM");
                return;
            }

            int address = 0xBCF3E2;
            List<byte> arr = new List<byte>();
            int[] intArr = Enumerable.Repeat(26 + (address & 0xffff), 13).ToArray();
            for (int i = 0; i < 13; i++)
            {
                intArr[i] += arr.Count;

                List<byte> tempArr = new List<byte>();
                var sub = allLevels.Where(e => e.zPos == i && e.visible)
                    .Select(e => (byte)e.levelCode).ToArray();
                tempArr.AddRange(sub);
                tempArr.Add(0);
                arr.AddRange(tempArr);
            }


            rom.WriteArrOfIntsToROM(intArr, address + 0);
            rom.WriteArrToROM(arr.ToArray(), address + 26);

        }

        private void WritePathDisplayArray()
        {
            if (paths.Count > 0x3b)
            {
                MessageBox.Show("Too many paths to fit in ROM");
                return;
            }

            int address = 0xBCF32A;
            List<byte> arr = new List<byte>();
            int[] intArr = Enumerable.Repeat(26 + (address & 0xffff), 13).ToArray();

            for (int i = 0; i < 13; i++)
            {
                intArr[i] += arr.Count;

                List<byte> tempArr = new List<byte>();
                var sub = paths.Where(e => 
                (e.start.zPos == i ||
                e.end.zPos == i) &&
                e.start.xPos > 0).ToList();
                //for (int j = 0; j < sub.Count - 1; j++)
                //{
                //    for (int k = 0; k < sub.Count; k++)
                //    {
                //        if (sub[j].start.levelCode == sub[k].end.levelCode && sub[j].end.levelCode == sub[k].start.levelCode)
                //        {
                //            sub.RemoveAt(k);
                //            j = -1;
                //            break;
                //        }
                //    }
                //}
                foreach (var path in sub)
                {
                    if (path.start.zPos == i)
                    {
                        tempArr.Add((byte)path.start.levelCode);
                        tempArr.Add((byte)path.end.levelCode);
                    }
                    else
                    {
                        tempArr.Add((byte)path.end.levelCode);
                        tempArr.Add((byte)path.start.levelCode);
                    }
                }

                tempArr.Add(0);
                tempArr.Add(0);
                arr.AddRange(tempArr);
            }


            rom.WriteArrOfIntsToROM(intArr, address + 0);
            rom.WriteArrToROM(arr.ToArray(), address + 26);


        }
    }
}
