using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class OverworldEdit : Form
    {
        #region Vars

        ROM rom;
        List<Level> allLevels = new List<Level>();
        Bitmap img;
        string current;
        List<StagePath> paths;

        string[] imageLocations = new string[]
        {
            "Main Overword/c116f1/7000/c10ff0/700/b9be03/100",
            "W1.1/c51012/7000/c50912/700/b9c103/100",
            "W1.2/c61757/7000/c61057/700/b9c003/100",
            "W2.1/c67cf7/7000/c675f7/700/b9c523/100",
            "W2.2/cc8bb4/7000/cc84b4/700/b9c423/100",
            "W4.1/f70000/7000/c40000/700/b9c323/100",
            "W4.2/f41558/7000/f40e57/700/b9c223/100",
            "W5.1/f20700/7000/f20000/700/b9cc83/100",
            "W5.2/ff0701/7000/ff0000/700/b9cd63/100",
            "W6.1/d10701/7000/d10000/700/b9d143/100",
            "W6.2/d16dc3/7000/d166c2/700/b9d243/100",
            "W3.1/ca0701/7000/ca0000/700/b9cf43/100",
            "W3.2/c828e4/7000/c821e4/700/b9d043/100",

        };
        Dictionary<string, int> levelIndices = new Dictionary<string, int>()
        {
            ["Main Overworld"] = 0,
            ["W1.1"] =1,
            ["W1.2"] =2,
            ["W2.1"] =3,
            ["W2.2"] =4,
            ["W4.1"] =5,
            ["W4.2"] =6,
            ["W5.1"] =7,
            ["W5.2"] =8,
            ["W6.1"] =9,
            ["W6.2"] =10,
            ["W3.1"] =11,
            ["W3.2"] =12,
        };

        public OverworldEdit(ROM rom)
        {
            InitializeComponent();
            this.rom = rom;

            LoadDataFromROM(rom);

            tabControl_editMode.SelectedIndex = 1;
            if (listBox_paths.Items.Count > 0)
            {
                listBox_paths.SelectedIndex = 0;
                listBox_paths_SelectedIndexChanged(0, new EventArgs());
            }
        }

        private void LoadDataFromROM(ROM rom)
        {
            comboBox_overworld.SelectedIndex = 0;
            allLevels = new List<Level>();
            paths = new List<StagePath>();

            GetLevels(rom);
            GetPaths(rom);
            //AddDefaultBends();
            //RemoveConnectionFromAssumed(0x31, 0xf5, 0x42);
            heldLvl = allLevels[0xeb];
            FillPathsByWorld();

            comboBox_overworld.SelectedIndex = 0;
            button_loadImage_Click(0, new EventArgs());
        }

        private void FillPathsByWorld()
        {
            var sub = paths.Where(e => e.start.zPos == comboBox_overworld.SelectedIndex ||
            e.end.zPos == comboBox_overworld.SelectedIndex)
            .Where(e => true).ToArray();
            listBox_paths.Items.Clear();
            listBox_paths.Items.AddRange(sub.ToArray());
            if (listBox_paths.Items.Count > 0)
            {
                listBox_paths.SelectedIndex = 0;
            }
        }

        private void AddDefaultBends()
        {
            for(int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                if (path.start.levelCode == 0x16 && path.end.levelCode == 0xc)
                {
                    path.visible = false;
                    paths.Add(new StagePath(allLevels[0x16], allLevels[0x16], allLevels[0x72]));
                    paths.Add(new StagePath(allLevels[0x16], allLevels[0x72], allLevels[0xc]));
                }
                if (path.start.levelCode == 0xee && path.end.levelCode == 0xea)
                {
                    path.visible = false;
                    paths.Add(new StagePath(allLevels[0xc], allLevels[0xee], allLevels[0x70]));
                    paths.Add(new StagePath(allLevels[0xc], allLevels[0x70], allLevels[0x71]));
                    paths.Add(new StagePath(allLevels[0xc], allLevels[0x71], allLevels[0xea]));
                }
                if (path.start.levelCode == 0xbf && path.end.levelCode == 0xf4)
                {
                    path.visible = false;
                    paths.Add(new StagePath(allLevels[0xbf], allLevels[0xbf], allLevels[0x73]));
                    paths.Add(new StagePath(allLevels[0xbf], allLevels[0x73], allLevels[0xf4]));
                }


            }
        }

        private void GetLevels(ROM rom)
        {
            for (int i = 0; i < 256; i++)
            {
                string str = rom.StringByLevelCode(i);
                Level level = new Level(i, rom);
                if (i == 0x68 || i >= 0xe0)
                {
                    level.visible = true;
                }

                allLevels.Add(level);
            }
        }

        private void GetPaths(ROM rom)
        {
            paths = new List<StagePath>();
            for (int i = 0; true; i += 3)
            {
                var arr = rom.ReadSubArray(rom.LINKTABLEA + i, 3, rom.rom.ToArray());
                if (arr[0] == 0)
                {
                    break;
                }
                int beat = arr[0],
                    start = arr[1],
                    end = arr[2];
                paths.Add(new StagePath(allLevels[beat], allLevels[start], allLevels[end]));
            }
        }
        #endregion

        private void button_loadImage_Click(object sender, EventArgs e)
        {
            DrawImage();
            Refresh3eListbox();
            FillPathsByWorld();
        }

        private void Refresh3eListbox()
        {
            listBox_3e.Items.Clear();
            var sub = allLevels.Where(e => e.zPos == comboBox_overworld.SelectedIndex/* && e.xPos != 0 && e.yPos != 0 && e.levelCode != 0 && e.visible*/).ToArray();
            listBox_3e.Items.AddRange(sub);
            listBox_3e.SelectedIndex = 0;
        }

        public void DrawImage()
        {
            int worldIndex = levelIndices[comboBox_overworld.SelectedItem.ToString()];

            string text = imageLocations[worldIndex];
            string[] arr = text.Split('/');
            current = arr[0];
            var offsetTile = Convert.ToInt32(arr[1], 16);
            var sizeTile = Convert.ToInt32(arr[2], 16);
            var offsetTilemap = Convert.ToInt32(arr[3], 16);
            var sizeTilemap = Convert.ToInt32(arr[4], 16);
            var offsetPalette = Convert.ToInt32(arr[5], 16);
            var sizePalette = Convert.ToInt32(arr[6], 16);

            Bitmap bmp = rom.DisplayImage(offsetTile, sizeTile, offsetTilemap, sizeTilemap, offsetPalette, sizePalette);

            bmp = DrawLevels(bmp);
            bmp = DrawPaths(bmp);

            DrawPBox(bmp);
            FillNumBoxes();
            //FillPathsByWorld();
        }

        private void FillNumBoxes()
        {
            if (tabControl_editMode.SelectedIndex == 0)
            {
                return;
                numericUpDown_3e.Value = heldLvl.levelCode;

                numericUpDown_x.Value = heldLvl.xPos;
                numericUpDown_y.Value = heldLvl.yPos;
                numericUpDown_z.Value = heldLvl.zPos;
            }
            else if (tabControl_editMode.SelectedIndex == 1 && paths.Count > 0)
            {
                if (listBox_paths.SelectedIndex == -1)
                    return;

                StagePath selectedPath = ((StagePath)listBox_paths.SelectedItem);
                Level levelA = selectedPath.start;
                Level levelB = selectedPath.end;
                //heldLvl = levelA;
                numericUpDown_up.Value = levelA.up;
                numericUpDown_down.Value = levelA.down;
                numericUpDown_left.Value = levelA.left;
                numericUpDown_right.Value = levelA.right;

                numericUpDown_eUp.Value = levelB.up;
                numericUpDown_eDown.Value = levelB.down;
                numericUpDown_eLeft.Value = levelB.left;
                numericUpDown_eRight.Value = levelB.right;

                numericUpDown_pathsClear.Value = selectedPath.clear.levelCode;
                numericUpDown_pathsStart.Value = selectedPath.start.levelCode;
                numericUpDown_pathsEnd.Value = selectedPath.end.levelCode;

                numericUpDown_x.Value = levelA.xPos;
                numericUpDown_y.Value = levelA.yPos;
                numericUpDown_z.Value = levelA.zPos;
            }
        }

        private void DrawPBox(Bitmap bmp)
        {
            if (pictureBox_mapPreview.Image != null)
            {
                pictureBox_mapPreview.Image.Dispose();
            }
            pictureBox_mapPreview.Image = bmp;
        }

        private Bitmap DrawPaths(Bitmap bmp)
        {
            int index = comboBox_overworld.SelectedIndex;
            foreach (var path in paths)
            {
                bmp = path.DrawOverworldPath(bmp, index, tabControl_editMode.SelectedIndex);
            }

            return bmp;

        }

        public Bitmap DrawLevels(Bitmap bmp)
        {
            int index = comboBox_overworld.SelectedIndex;
            foreach (var lvl in allLevels)
            {
                bmp = lvl.DrawOverworldLevel(bmp, index);
            }

            return bmp;
        }
        private void RemoveConnectionFromAssumed(int clear, int start, int end)
        {
            foreach (var path in paths)
            {
                if (path.clear.levelCode == clear &&
                    path.start.levelCode == start &&
                    path.end.levelCode == end)
                {
                    //path.visible = false;
                    path.writeSave = false;
                }
            }
        }

        private void button_reloadROM_Click(object sender, EventArgs e)
        {
            LoadDataFromROM(rom);
        }

        private void OverworldEdit_Load(object sender, EventArgs e)
        {

        }

        private void tabControl_editMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawImage();
            tabControl_editMode.SelectedIndex = 1;
        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            if (tabControl_editMode.SelectedIndex == 1)
            {
                button_pathApply_Click(0, new EventArgs());
                return;
            }
            if (pictureBox_mapPreview.Image != null)
            {
                int _3e = (int)numericUpDown_3e.Value;
                var s = allLevels[_3e];
                s.xPos = (int)numericUpDown_x.Value;
                s.yPos = (int)numericUpDown_y.Value;
                s.zPos = (int)numericUpDown_z.Value;
                s.up = (int)numericUpDown_up.Value;
                s.down = (int)numericUpDown_down.Value;
                s.left = (int)numericUpDown_left.Value;
                s.right = (int)numericUpDown_right.Value;
                DrawImage();
            }
            button_loadImage_Click(0, new EventArgs());
        }

        private void button_autoDirection_Click(object sender, EventArgs e)
        {
            var sub = allLevels.Where(el => el.zPos == comboBox_overworld.SelectedIndex);
            foreach (var lvl in sub)
            {

            }
        }

        private void listBox_3e_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_3e.SelectedIndex > -1)
            {
                heldLvl = (Level)listBox_3e.SelectedItem;
            }
            DrawImage();
        }

        private void button_pathsClear_Click(object sender, EventArgs e)
        {
            paths = new List<StagePath>();
            paths.Add(new StagePath(allLevels[0x16], allLevels[0xeb], allLevels[0xec]));
            listBox_paths.Items.Clear();
            button_loadImage_Click(0, new EventArgs());
            if (listBox_paths.Items.Count > 0)
            {
                listBox_paths.SelectedIndex = 0;
                listBox_paths_SelectedIndexChanged(0, new EventArgs());
            }

        }

        private void listBox_paths_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_paths.SelectedIndex >= 0)
            {
                FillNumBoxes();
            }
        }

        private void button_addPath_Click(object sender, EventArgs e)
        {
            //3b
            StagePath stagePath = new StagePath();
            stagePath.clear = allLevels[0x16];
            stagePath.start = allLevels[0x16];
            stagePath.end = allLevels[0x16];

            listBox_paths.Items.Add(stagePath);
            paths.Add(stagePath);
            listBox_paths.SelectedIndex = listBox_paths.Items.Count - 1;
        }

        private void button_pathApply_Click(object sender, EventArgs e)
        {
            var selected = (StagePath)listBox_paths.SelectedItem;
            Level start = selected.start;
            Level end = selected.end;

            int clearInt = (int)numericUpDown_pathsClear.Value;
            int startInt = (int)numericUpDown_pathsStart.Value;
            int endInt = (int)numericUpDown_pathsEnd.Value;

            selected.clear = allLevels[clearInt];
            selected.start = allLevels[startInt];
            selected.end = allLevels[endInt];

            selected.clear.zPos = comboBox_overworld.SelectedIndex;

            var sUp = (int)numericUpDown_up.Value;
            var sDown = (int)numericUpDown_down.Value;
            var sLeft = (int)numericUpDown_left.Value;
            var sRight = (int)numericUpDown_right.Value;

            var eUp = (int)numericUpDown_eUp.Value;
            var eDown = (int)numericUpDown_eDown.Value;
            var eLeft = (int)numericUpDown_eLeft.Value;
            var eRight = (int)numericUpDown_eRight.Value;

            start.SetDirections(sUp, sDown, sLeft, sRight);
            end.SetDirections(eUp, eDown, eLeft, eRight);

            int _3e = (int)start.levelCode;
            var s = allLevels[_3e];
            s.xPos = (int)numericUpDown_x.Value;
            s.yPos = (int)numericUpDown_y.Value;
            s.zPos = (int)numericUpDown_z.Value;
            s.up = (int)numericUpDown_up.Value;
            s.down = (int)numericUpDown_down.Value;
            s.left = (int)numericUpDown_left.Value;
            s.right = (int)numericUpDown_right.Value;
            DrawImage();



            button_loadImage_Click(0, new EventArgs());

        }

        private void button_remove_Click(object sender, EventArgs e)
        {
            if (listBox_paths.SelectedIndex != -1)
            {
                var path = (StagePath)listBox_paths.SelectedItem;
                listBox_paths.Items.Remove(path);
                paths.Remove(path);
                if(listBox_paths.Items.Count > 0)
                {
                    listBox_paths.SelectedIndex = 0;
                }
                DrawImage();
            }

        }
    }
}
