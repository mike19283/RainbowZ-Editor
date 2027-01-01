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
    public partial class OverworldAdvanced : Form
    {
        int arrayAddressHeads = 0;
        int arrayAddressPaths = 0;
        ROM rom;
        List<LevelAndCode> allLevels = new List<LevelAndCode>();

        public OverworldAdvanced(ROM rom)
        {
            InitializeComponent();
            this.rom = rom;
            string[] maps = new string[]
            {
                "Overworld",
                "W1.1",
                "W1.2",
                "W2.1",
                "W2.2",
                "W4.1",
                "W4.2",
                "W5.1",
                "W5.2",
                "W6.1",
                "W6.2",
                "W3.1",
                "W3.2",
            };
            listBox_map.Items.AddRange(maps);
            listBox_map.SelectedIndex = 0;
            button_reloadConnections_Click(0, new EventArgs());

            string[] allLevelsR = rom.levelNameByCode.Select(e =>
            {
                string @return = e.Value;
                if (@return.Contains("start"))
                {
                    @return = @return.Split('(')[0];
                }
                return @return;
            }).ToArray();
            allLevels = allLevelsR.Select((e, i) => new LevelAndCode(new KeyValuePair<int, string>(i, e))).ToList();

            allLevels = allLevels.OrderBy(e => e.str).ToList();

            listBox_3e.Items.AddRange(allLevels.ToArray());

            numericUpDown_3e.Value = 0x16;
            button_3eLoad_Click(0, new EventArgs());

            listBox_boss.SelectedIndex = 0;

        }

        private void listBox_map_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetHeadArray();
            GetPathArray();

        }

        private void GetPathArray(int x = 1)
        {
            listBox_paths.Items.Clear();
            int map = listBox_map.SelectedIndex;
            arrayAddressPaths = 0xbc0000 + (rom.Read16(rom.LEVELPATHS + map * 2));
            for (int i = 0; true; i += 2)
            {
                int d = rom.Read16(arrayAddressPaths + i);
                if (d == 0)
                    break;
                int s = (byte)(d >> 0);
                int e = (byte)(d >> 8);
                listBox_paths.Items.Add($"({s.ToString("X2")}, {e.ToString("X2")})");
            }
            if (x == 1)
            {
                listBox_paths.SelectedIndex = 0;
            }

        }

        private void GetHeadArray(int x = 1)
        {
            listBox_heads.Items.Clear();
            int map = listBox_map.SelectedIndex;
            arrayAddressHeads = rom.ReadArrAddress(rom.LEVELHEADS, map * 2);
            int d = -1;
            for (int i = 0; d != 0; i++)
            {
                d = rom.Read8(arrayAddressHeads + i);
                if (d != 0)
                    listBox_heads.Items.Add(d.ToString("X2"));
            }
            if (x == 1)
            {
                listBox_heads.SelectedIndex = 0;
            }
        }

        private void listBox_heads_SelectedIndexChanged(object sender, EventArgs e)
        {
            int head = listBox_heads.SelectedIndex;
            numericUpDown_head.Value = rom.Read8(arrayAddressHeads + head);
        }

        private void button_headApply_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            int val = (int)numericUpDown_head.Value;
            int head = listBox_heads.SelectedIndex;
            rom.Write8(arrayAddressHeads + head, val);
            int index = listBox_map.SelectedIndex;
            if ((int)sender != 0)
            {
                listBox_map_SelectedIndexChanged(0, new EventArgs());
            }
        }

        private void AlwaysReadSavePaths()
        {
            // Read assumed to full
            // Read full table instead of assumed
            rom.Write24(0xbcba5d + 1, rom.LINKTABLEA + 0);
            rom.Write24(0xbcba45 + 1, rom.LINKTABLEA + 1);
            rom.Write24(0xbcba4d + 1, rom.LINKTABLEA + 2);
        }

        private void button_applyPaths_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            int path = listBox_paths.SelectedIndex;
            int start = (int)numericUpDown_pathStart.Value;
            rom.Write8(arrayAddressPaths + path * 2 + 0, start);
            int end = (int)numericUpDown_endPath.Value;
            rom.Write8(arrayAddressPaths + path * 2 + 1, end);
            if (!(sender is int))
            {
                listBox_map_SelectedIndexChanged(0, new EventArgs());
            }
        }

        private void listBox_paths_SelectedIndexChanged(object sender, EventArgs e)
        {
            int path = listBox_paths.SelectedIndex;
            int start = rom.Read8(arrayAddressPaths + path * 2 + 0);
            int end = rom.Read8(arrayAddressPaths + path * 2 + 1);
            numericUpDown_pathStart.Value = start;
            numericUpDown_endPath.Value = end;
        }

        private void button_reloadConnections_Click(object sender, EventArgs e)
        {
            GetSaveArray();
            GetMultiArray();
        }

        private void GetSaveArray()
        {
            listBox_saveLUT.Items.Clear();
            int d = -1;
            for (int i = 0; true; i += 3)
            {
                var arr = rom.ReadSubArray(rom.LINKTABLEA + i, 3, rom.rom.ToArray());
                if (arr[0] == 0)
                {
                    break;
                }
                var str = $"{GetHex(arr[0])} - ({GetHex(arr[1])}, {GetHex(arr[2])})";
                listBox_saveLUT.Items.Add(str);

            }
            listBox_saveLUT.SelectedIndex = 0;
        }

        private static string GetHex(byte d)
        {
            return d.ToString("X2");
        }

        private void listBox_saveLUT_SelectedIndexChanged(object sender, EventArgs e)
        {
            int saveIndex = listBox_saveLUT.SelectedIndex;
            var arr = rom.ReadSubArray(rom.LINKTABLEA + saveIndex * 3, 3, rom.rom.ToArray());
            numericUpDown_saveClear.Value = arr[0];
            numericUpDown_saveStart.Value = arr[1];
            numericUpDown_saveEnd.Value = arr[2];

        }

        private void button_saveConnections_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            int saveIndex = listBox_saveLUT.SelectedIndex;
            byte clear = (byte)numericUpDown_saveClear.Value;
            byte start = (byte)numericUpDown_saveStart.Value;
            byte end = (byte)numericUpDown_saveEnd.Value;
            byte[] arr = new byte[] { clear, start, end };

            rom.WriteArrToROM(arr, rom.LINKTABLEA + saveIndex * 3);

            GetSaveArray();


        }

        private void GetMultiArray()
        {
            listBox_multiConnections.Items.Clear();
            int d = -1;
            for (int i = 0; true; i += 3)
            {
                var arr = rom.ReadSubArray(rom.LINKTABLEB + i, 3, rom.rom.ToArray());
                if (arr[0] == 0)
                {
                    break;
                }
                var str = $"{GetHex(arr[0])} - ({GetHex(arr[1])}, {GetHex(arr[2])})";
                listBox_multiConnections.Items.Add(str);

            }
            listBox_multiConnections.SelectedIndex = 0;
        }

        private void listBox_multiConnections_SelectedIndexChanged(object sender, EventArgs e)
        {
            int multiIndex = listBox_multiConnections.SelectedIndex;
            var arr = rom.ReadSubArray(rom.LINKTABLEB + multiIndex * 3, 3, rom.rom.ToArray());
            numericUpDown_multiClear.Value = arr[0];
            numericUpDown_multiStart.Value = arr[1];
            numericUpDown_multiEnd.Value = arr[2];

        }

        private void button_multi_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            int multiIndex = listBox_multiConnections.SelectedIndex;
            byte clear = (byte)numericUpDown_multiClear.Value;
            byte start = (byte)numericUpDown_multiStart.Value;
            byte end = (byte)numericUpDown_multiEnd.Value;
            byte[] arr = new byte[] { clear, start, end };

            rom.WriteArrToROM(arr, rom.LINKTABLEB + multiIndex * 3);

            GetMultiArray();


        }

        private void button_3eLoad_Click(object sender, EventArgs e)
        {

            int levelCode = (int)numericUpDown_3e.Value;
            //listBox_3e.SelectedIndex = Global.GetIndexOfCode(allLevels, levelCode);
            listBox_3e.SelectedIndex = allLevels.FindIndex(el => el.code == levelCode);
        }

        private void listBox_3e_SelectedIndexChanged(object sender, EventArgs e)
        {
            int lc = ((LevelAndCode)listBox_3e.SelectedItem).code;
            numericUpDown_3e.Value = lc;
            numericUpDown_x.Value = rom.Read8(rom.LEVELCOORDSX + lc);
            numericUpDown_y.Value = rom.Read8(rom.LEVELCOORDSY + lc);
            numericUpDown_z.Value = rom.Read8(rom.LEVELCOORDSZ + lc);

            numericUpDown_up.Value = rom.Read8(rom.DIRECTIONUP + lc);
            numericUpDown_down.Value = rom.Read8(rom.DIRECTIONDOWN + lc);
            numericUpDown_left.Value = rom.Read8(rom.DIRECTIONLEFT + lc);
            numericUpDown_right.Value = rom.Read8(rom.DIRECTIONRIGHT + lc);
        }

        private void button_3eSet_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            int lc = ((LevelAndCode)listBox_3e.SelectedItem).code;
            int x = (int)numericUpDown_x.Value;
            int y = (int)numericUpDown_y.Value;
            int z = (int)numericUpDown_z.Value;
            int u = (int)numericUpDown_up.Value;
            int d = (int)numericUpDown_down.Value;
            int l = (int)numericUpDown_left.Value;
            int r = (int)numericUpDown_right.Value;

            rom.Write8(rom.LEVELCOORDSX + lc, x);
            rom.Write8(rom.LEVELCOORDSY + lc, y);
            rom.Write8(rom.LEVELCOORDSZ + lc, z);
            rom.Write8(rom.DIRECTIONUP + lc, u);
            rom.Write8(rom.DIRECTIONDOWN + lc, d);
            rom.Write8(rom.DIRECTIONLEFT + lc, l);
            rom.Write8(rom.DIRECTIONRIGHT + lc, r);

            button_3eLoad_Click(0, new EventArgs());

        }

        private void button_applyAll_Click(object sender, EventArgs e)
        {
            AlwaysReadSavePaths();

            button_3eSet_Click(0, new EventArgs());
            button_applyPaths_Click(0, new EventArgs());
            button_headApply_Click(0, new EventArgs());
            button_multi_Click(0, new EventArgs());
            button_saveConnections_Click(0, new EventArgs());
            button_world_Click(0, new EventArgs());

            listBox_map_SelectedIndexChanged(0, new EventArgs());
        }

        private void GetWorldTerminate()
        {

        }

        private void listBox_boss_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox_boss.SelectedIndex;
            int addr = rom.WORLDCLEARRESULT[index];
            numericUpDown_worldS.Value = rom.Read8(addr + 2);
            numericUpDown_worldE.Value = rom.Read8(addr + 1);
        }

        private void button_world_Click(object sender, EventArgs e)
        {
            int index = listBox_boss.SelectedIndex;
            int addr = rom.WORLDCLEARRESULT[index];
            rom.Write8(addr + 2, (int)numericUpDown_worldS.Value);
            rom.Write8(addr + 1, (int)numericUpDown_worldE.Value);
            listBox_boss_SelectedIndexChanged(0, new EventArgs());

        }

        private void mirrorAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i <= 0xff; i++)
            {
                int address = i + rom.LEVELCOORDSZ;
                int zVal = rom.Read8(address);
                if (zVal != 0)
                {
                    if (zVal % 2 == 0)
                    {
                        rom.Write8(address, zVal - 1);
                    }
                    else
                    {
                        rom.Write8(address, zVal + 1);
                    }
                }
            }
            for (int i = 1; i <= 0xc; i += 2)
            {
                int index = i * 2;
                int curr = rom.Read16(rom.LEVELHEADS + index + 0);
                int next = rom.Read16(rom.LEVELHEADS + index + 2);
                rom.Write16(rom.LEVELHEADS + index + 0, next);
                rom.Write16(rom.LEVELHEADS + index + 2, curr);

                curr = rom.Read16(rom.LEVELPATHS + index + 0);
                next = rom.Read16(rom.LEVELPATHS + index + 2);
                rom.Write16(rom.LEVELPATHS + index + 0, next);
                rom.Write16(rom.LEVELPATHS + index + 2, curr);

                // Swap palettes
                curr = rom.Read16(rom.PALETTEBYMAP + index + 0);
                next = rom.Read16(rom.PALETTEBYMAP + index + 2);
                rom.Write16(rom.PALETTEBYMAP + index + 0, next);
                rom.Write16(rom.PALETTEBYMAP + index + 2, curr);





            }
            for (int i = 1; i <= 0xc; i += 2)
            {
                // Swap tilemaps
                int index32 = i * 4;
                int curr = (int)rom.Read32(rom.TILEMAPBYMAP + index32 + 0);
                int next = (int)rom.Read32(rom.TILEMAPBYMAP + index32 + 4);
                rom.Write32(rom.TILEMAPBYMAP + index32 + 0, next);
                rom.Write32(rom.TILEMAPBYMAP + index32 + 4, curr);

                // Swap tiles
                index32 = i * 4;
                curr = (int)rom.Read32(rom.TILESBYMAP + index32 + 0);
                next = (int)rom.Read32(rom.TILESBYMAP + index32 + 4);
                rom.Write32(rom.TILESBYMAP + index32 + 0, next);
                rom.Write32(rom.TILESBYMAP + index32 + 4, curr);

            }

            button_reloadConnections_Click(0, new EventArgs());
            button_3eLoad_Click(0, new EventArgs());

            MessageBox.Show("Done");
        }
    }
}
 