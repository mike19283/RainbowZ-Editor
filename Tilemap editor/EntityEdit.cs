using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class EntityEdit : Form
    {
        ROM rom;
        DKCLevel thisLevel;
        Form1 form;
        List<int> commonEntities;
        List<int> commonEntitiesType;
        string lvlName;
        CrocPointEdit cpe = new CrocPointEdit();
        bool updateDrawScreen = true;


        public EntityEdit(DKCLevel thisLevel, ROM rom, Form1 form)
        {
            try
            {
                InitializeComponent();
                commonEntities = form.commonEntities;
                commonEntitiesType = form.commonEntitiesType;
                this.thisLevel = thisLevel;
                this.rom = rom;
                this.form = form;

                drawSpawnBoxToolStripMenuItem.Checked = Global.drawSpawnBox;

                label_extrasAvailable.Text = $"Extras\nAvailable:\n{thisLevel.extraEntitiesAvailable.ToString("X")}";
                label_extraAdressStart.Text = $"{thisLevel.extraEntitiesAddress.ToString("X")}";
                lvlName = thisLevel.lvlName;
                checkBox_playerSpawn.Checked = Global.playerChecked;

                CheckMiscValues();

                forRainbowMarioToolStripMenuItem.Checked = rom.CheckMario();



                listBox_entities.Items.Clear();
                listBox_entities.Items.AddRange(thisLevel.entities.ToArray());
                listBox_entities.SelectedIndex = 0;

                string commonStr = rom.sd.Read("Common", lvlName);
                string[] spl = commonStr.Split(',');
                var pointers = spl.Select(el => Convert.ToInt32(el, 16)).ToList();
                bonusExitLeftToolStripMenuItem.Checked = rom.Read8(0xb6c487) == 0x30;
                animalsSwapDefaultRunToolStripMenuItem.Checked = rom.Read16LDA(0x80873a) != 0x877b;
                //commonEntities = pointers;
            } catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            try
            {
                var names = commonEntities.Select(el => rom.objectStringByPointer[el]).ToArray();
                listBox_common.Items.AddRange(names);
                int size = 14;
                vScrollBar_size.Value = size;
                label_size.Text = "Size " + size.ToString();
            }
            catch { }
        }


        private void listBox_entities_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cpe.Visible)
            {
                cpe.Visible = false;
            }
            OpenPointsEdit();

            try
            { 
                foreach (var ent in thisLevel.entities)
                {
                    ent.selected = false;
                }
                var entity = (Entity)listBox_entities.SelectedItem;
                entity.selected = true;
                numericUpDown_entityType.Value = Math.Abs(entity.type);
                numericUpDown_entityX.Value = Math.Abs(entity.x);
                numericUpDown_entityY.Value = Math.Abs(entity.y);
                numericUpDown_entityPointer.Value = Math.Abs(entity.pointer);
                button_openPalette.Enabled = entity.palettePointer != 0;
                label_address.Text = entity.address.ToString("X6");
                button_scriptEdit.Enabled = true;
                if (updateDrawScreen)
                    form.DrawScreen();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void button_selectEntity_Click(object sender, EventArgs e)
        {

            try
            {
                Popup pop = new Popup(rom, (int)numericUpDown_entityPointer.Value);
                if (pop.ShowDialog() == DialogResult.OK)
                {
                    string select = pop.@object;
                    int index = rom.objectIndexByString[select];
                    int value = rom.objectCodeByIndex[index];
                    if (!rom.CheckMario() && (value < 0x8000 && !rom.CheckSignature()))
                    {
                        MessageBox.Show("This applies ASM.", "WARNING");
                        if (MessageBox.Show("Continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            form.LoadSch1eyBins();
                        }
                        else
                        {
                            return;
                        }
                    }

                    numericUpDown_entityPointer.Value = value;
                    if (!rom.TestEntityKeyValue(value))
                    {
                        return;
                    }
                    if  ((rom.objectStringByPointer[value]).Contains("TRIGGER"))
                    {
                        numericUpDown_entityType.Value = 8;
                        return;
                    }
                    
                    var ekv = rom.GetEntityKeyValue(value);
                    if (!((ekv.ContainsKey(0xd11) || ekv.ContainsKey(0x8100)) && ekv.ContainsKey(0x8800)))
                    //if (value == 0x23 || (value >= 0x25 && value <= 0x27)
                    //    || (value >= 0x132 && value <= 0x137)
                    //    || value == 0x1f || value == 0x21 || value == 0x22
                    //    || (value >= 0xe8bd && value <= 0xeabb)
                    //    || (index >= 0x1 && index <= 0xe6))
                    {
                        numericUpDown_entityType.Value = 2;
                    }
                    if (ekv[0xd45].values[0] == 0x31)
                    {
                        numericUpDown_entityType.Value = 4; 
                    }
                            
                    if (value == 0xe0ab || value == 0xe0c1 || value == 0xe0d7 || value == 0xe07f || value == 0xe095)
                    {
                        numericUpDown_entityType.Value = 0xd;
                    }
                    if (select.Contains("Script"))
                    {
                        numericUpDown_entityType.Value = 5;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;

            if (!rom.CheckMario() && (numericUpDown_entityPointer.Value < 0x8000 && !rom.CheckSignature()) &&
                (numericUpDown_entityType.Value == 1 || numericUpDown_entityType.Value == 2 ||
                numericUpDown_entityType.Value == 0xe || numericUpDown_entityType.Value == 0xf))
            {
                MessageBox.Show("This applies ASM.", "WARNING");
                if (MessageBox.Show("Continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    form.LoadSch1eyBins();
                }
                else
                {
                    return;
                }
            }
            RainbowMario();
            entity.type = (int)numericUpDown_entityType.Value;
            entity.x = (int)numericUpDown_entityX.Value;
            entity.y = (int)numericUpDown_entityY.Value;
            entity.pointer = (int)numericUpDown_entityPointer.Value;
            var value = numericUpDown_entityPointer.Value;
            if (value == 0x23 || (value >= 0x25 && value <= 0x27)
            || (value >= 0x132 && value <= 0x137)
            || value == 0x1f || value == 0x21 || value == 0x22
            || (value >= 0xe8bd && value <= 0xeabb)) 
            {
                entity.type = 2;
            }
            // UNCONFIRMED?
            if (entity.type == 5)
            {
                //rom.Write16(0xbdfc63, 0xeaea);
            }

            var address = entity.address;
            address &= (address > 0x7fffff ? 0x3fffff : 0xffffff);
            string str = (address).ToString("x");
            //Clipboard.SetText(str);
            Global.entityEdit = true;

            int pointer = (int)numericUpDown_entityPointer.Value;

            form.DrawScreen();
            // 1-1
            if (entity.wram[0xd45] == 0x6f)
            {
                Global.edit1_1 = true;
            }
            // Checkpoints
            if (entity.wram[0xd45] == 0x4a)
            {
                Global.editCheckpoint = true;
            }
            int index = listBox_entities.SelectedIndex;
            listBox_entities.Items.Clear();
            listBox_entities.Items.AddRange(thisLevel.entities.ToArray());
            listBox_entities.SelectedIndex = index;

            int type = (int)numericUpDown_entityType.Value;

            if (!commonEntities.Contains(pointer))
            {
                if (commonEntities.Contains(pointer)/* || entity.type == 2*/ || entity.type == 5)
                {
                    if (numericUpDown_entityType.Value == 5)
                    {
                        form.Level_select_Click(0, new EventArgs());
                    }
                }
                commonEntities.Add(pointer);
                commonEntitiesType.Add(type);
                try
                {

                    listBox_common.Items.Add(rom.objectStringByPointer[pointer]);
                }
                catch { }

            }
            var asString = commonEntities.Select(el => el.ToString("X4")).ToArray();
            var asStr = String.Join(",", asString);
            rom.sd.Write("Common", lvlName, asStr);
            rom.sd.SaveRbs();

            //thisLevel.entities = thisLevel.ScanObjectMap();
            //RefreshEntityListbox();

        }


        private void button_editor_Click(object sender, EventArgs e)
        {
            int[] types = new int[] { 5, 8, 9, 0xa, 0xb, 0xc };
            int type_ = (int)numericUpDown_entityType.Value;
            if (Array.IndexOf(types, type_) != -1)
                return;

            try
            {
                EntityEditor editor = new EntityEditor(rom, (int)numericUpDown_entityPointer.Value);

                editor.ShowDialog();
                //int index = listBox_entities.SelectedIndex;
                form.Level_select_Click(0, new EventArgs());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bad pointer");
            }

        }

        private void listBox_entities_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            button_editor_Click(0, new EventArgs());
        }


        private void listBox_entities_MouseDown(object sender, MouseEventArgs e)
        {
            if (((MouseEventArgs)e).Button == MouseButtons.Right)
            {
                //button_editor_Click(0, new EventArgs());
                button_selectEntity_Click(0, new EventArgs());
            }

        }
        public void SelectEntity (int num)
        {
            listBox_entities.SelectedIndex = num;
        }
        public void MoveEntity(int x, int y, bool snap)
        {
            if (!snap)
            {
                numericUpDown_entityX.Value = x;
                numericUpDown_entityY.Value = y;
            }
            else
            {
                int ogX = (int)numericUpDown_entityX.Value;
                int ogY = (int)numericUpDown_entityY.Value;
                var pnt = Global.MoveSnapPoint(ogX, ogY, x, y, form.snapPrecision);
                numericUpDown_entityX.Value = pnt.X;
                numericUpDown_entityY.Value = pnt.Y;
            }
            numericUpDown_entityX.Refresh();
            numericUpDown_entityY.Refresh();
            button_apply_Click(0, new EventArgs());

        }

        private void numericUpDown_entityPointer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_apply_Click(0, new EventArgs());
            }
        }

        private void listBox_common_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox_common.SelectedIndex;
            if (index == -1)
            {
                return;
            }
            numericUpDown_entityPointer.Value = commonEntities[index];
            numericUpDown_entityType.Value = commonEntitiesType[index];
        }

        private void listBox_common_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int index = listBox_common.SelectedIndex;
                if (index == -1)
                {
                    return;
                }
                commonEntities.RemoveAt(index);
                commonEntitiesType.RemoveAt(index);
                listBox_common.Items.RemoveAt(index);

                // Write to sd and save
                var asStringArr = commonEntities.Select(el => el.ToString("X4")).ToArray();
                var asStr = String.Join(",", asStringArr);
                rom.sd.Write("Common", lvlName, asStr);
                rom.sd.SaveRbs();
            }
        }

        private void button_addLevelToCommon_Click(object sender, EventArgs e)
        {
            int current = listBox_entities.SelectedIndex;
            int size = listBox_entities.Items.Count;
            for (int i = 0; i < size; i++)
            {
                listBox_entities.SelectedIndex = i;
                numericUpDown_entityPointer.Refresh();
                button_apply_Click(0, new EventArgs());
            }
            listBox_entities.SelectedIndex = current;
            numericUpDown_entityPointer.Refresh();
            button_apply_Click(0, new EventArgs());
        }

        private void button_maxX_Click(object sender, EventArgs e)
        {
            Entity ent = (Entity)listBox_entities.Items[listBox_entities.Items.Count - 1];
            int size = ent.x + 1;
            size = (size > 0xffff) ? 0xffff : size;
            numericUpDown_entityX.Value = 0x7fff;
            numericUpDown_entityX.Value = size;
            button_apply_Click(0, new EventArgs());
        }

        private void button_getAddress_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;
            int addr = entity.address;
            addr &= (addr > 0x7fffff ? 0x3fffff : 0xffffff);
            string str = addr.ToString("X");
            Clipboard.Clear();
            Clipboard.SetText(str);
        }
        public void MoveEntity(Entity edit)
        {
            updateDrawScreen = false;

            int index = edit.local;
            listBox_entities.Items[index] = edit;
            updateDrawScreen = true;

            numericUpDown_entityX.Value = edit.x;
            numericUpDown_entityY.Value = edit.y;
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (listBox_entities.Items.Count <= 1)
            {
                MessageBox.Show("There must be at least 1 entity!");
                return;
            }
            int index = listBox_entities.SelectedIndex;
            if (index == -1)
            {
                index = 0;
            }
            var obj = (Entity)listBox_entities.Items[index];
            if (obj.setEntity)
            {
                MessageBox.Show("Unable to remove");
                return;
            }
            var zeroEntities = thisLevel.entities.Where(el => !el.setEntity);
            rom.WriteArrToROM(Enumerable.Repeat((byte)0, zeroEntities.Count()).ToArray(), thisLevel.entities[0].address);

            ZeroOutEntities();
            //listBox_entities.Items.Remove(obj);
            thisLevel.entities.RemoveAt(index);
            listBox_entities.Items.Clear();
            listBox_entities.Items.AddRange(thisLevel.entities.ToArray());

            listBox_entities.SelectedIndex = 0;
            form.Level_select_Click(0, new EventArgs());

        }

        private void ZeroOutEntities()
        {
            var zeros = Enumerable.Repeat((byte)0, 8).ToArray();
            foreach (var entity in thisLevel.entities)
            {
                rom.WriteArrToROM(zeros, entity.address);
            }
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            string toAddStr = Prompt.ShowDialog("How many do you want to add?", "Entity");
            int count = 0;
            try
            {
                count = Convert.ToInt32(toAddStr, 16);
            }
            catch
            {
                return;
            }
            if (count > thisLevel.extraEntitiesAvailable)
            {
                MessageBox.Show("Too many");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Entity ent = CreateNullEntity(i);
                ent.pointer = 0xa51f;
                listBox_entities.Items.Add(ent);
                thisLevel.entities.Add(ent);

            }

            thisLevel = null;
            form.Level_select_Click(0, new EventArgs());
            //form.Level_select_Click(0, new EventArgs());
        }
        private Entity CreateNullEntity (int count)
        {
            Entity @return = new Entity();
            @return.local = Entity.counter++;
            @return.type = 1;
            @return.pointer = 0xa51f;
            @return.y = 256;
            @return.level = thisLevel;

            var panel = form.GetPanel();
            int panelX = panel.HorizontalScroll.Value;
            int xPos = (panelX) + (thisLevel.lvlXBoundStart & 0xffff) + count * 0x20 + 0x100 + 8;
            @return.x = xPos;
            @return.rom = rom;

            return @return;
        }

        private void button_openPalette_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;
            int x = entity.palettePointer;
            Palette_Editor pEdit = new Palette_Editor(rom, rom.sd, x, false);
            pEdit.ClickGetPalette();
            pEdit.ShowDialog();
        }

        private void levelCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button_scriptEdit_Click(object sender, EventArgs e)
        {
            string cat = "CustomSet - " + Global.FileNameParse(rom.fileName) + "-" + thisLevel.lvlName;
            var dict = rom.sd.ReadCategory(cat);
            int[] values = dict.Values.Select(e2 => Convert.ToInt32(e2,16)).ToArray();
            if (values.Length == 0)
                return;

            EntityEdit_ScriptEdi entityEdit_set = new EntityEdit_ScriptEdi(rom, dict); 

            if (entityEdit_set.ShowDialog() == DialogResult.OK)
            {
                numericUpDown_entityType.Value = 5;
                numericUpDown_entityPointer.Value = entityEdit_set.address;
            }



            //var temp = Entity.counter;
            //try
            //{
            //    var entity = (Entity)listBox_entities.SelectedItem;
            //    int address = entity.pointer | 0xbd0000;
            //    EntityEdit_ScriptEdi script = new EntityEdit_ScriptEdi(rom, address + 8, thisLevel, form);
            //    script.ShowDialog();
            //}
            //catch { }

            //Entity.counter = temp;
        }

        private void button_shiftUp_Click(object sender, EventArgs e)
        {
            int index = listBox_entities.SelectedIndex;
            if (index > 0)
            {
                Entity temp = (Entity)listBox_entities.SelectedItem;
                thisLevel.entities.RemoveAt(index);
                thisLevel.entities.Insert(index - 1, temp);
                RefreshEntityListbox();
                listBox_entities.SelectedIndex = index - 1;
            }
        }

        private void button_shiftDown_Click(object sender, EventArgs e)
        {
            int index = listBox_entities.SelectedIndex;
            if (index < listBox_entities.Items.Count - 1)
            {
                Entity temp = (Entity)listBox_entities.SelectedItem;
                thisLevel.entities.RemoveAt(index);
                thisLevel.entities.Insert(index + 1, temp);
                RefreshEntityListbox();
                listBox_entities.SelectedIndex = index + 1;
            }

        }
        private void RefreshEntityListbox()
        {
            listBox_entities.Items.Clear();
            listBox_entities.Items.AddRange(thisLevel.entities.ToArray());
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            Entity temp = (Entity)listBox_entities.SelectedItem;
            //int code = temp.pointer;
            int code = (int)numericUpDown_entityPointer.Value;
            Search search = new Search(form, code, rom);
            search.Show();
        }

        private void button_addScript_Click(object sender, EventArgs e)
        {
            string toAddStr = Prompt.ShowDialog("How big do you want your set to be?", "Set");
            if (toAddStr == "")
            {
                return;
            }
            int count = Convert.ToInt32(toAddStr, 16);
            // Do we have enough free space for the set?
            if (count > thisLevel.extraEntitiesAvailable - 1)
            {
                MessageBox.Show("Not enough space for that many");
                return;
            }

            // Where is this set starting?
            int setStart = thisLevel.extraEntitiesFinalAddress - (count * 8) - 8;
            var dummyEntity = Enumerable.Repeat(new byte[] { 0x01, 0, 0, 0, 0, 0, 0x1f, 0xa5 }, count).ToArray();
            //MessageBox.Show($"Pointer = {(setStart & 0xffff).ToString("X")}. WRITE THIS DOWN!");
            int address = setStart + 8;
            foreach (var arr in dummyEntity)
            {
                rom.WriteArrToROM(arr, address);
                address += 8;
            }

            Thread.Sleep(500);
            //
            var str = Prompt.ShowDialog("Name this set", "Set Name");

            string cat = "CustomSet - " + Global.FileNameParse(rom.fileName) + "-" + thisLevel.lvlName;
            string id = (setStart & 0xffff).ToString("X");
            rom.sd.Write(cat, str, id);
            rom.sd.SaveRbs();
            MessageBox.Show($"Added set. Pointer = { (setStart & 0xffff).ToString("X")}.");

            form.Level_select_Click(0, new EventArgs());
         }

        private void button_clearSets_Click(object sender, EventArgs e)
        {
            string cat = "CustomSet - " + Global.FileNameParse(rom.fileName) + "-" + thisLevel.lvlName;
            var dict = rom.sd.ReadCategory(cat);
            int[] pointers = dict.Values.Select(e2 => Convert.ToInt32(e2, 16)).ToArray();
            foreach (var p in pointers)
            {
                int address = 0xbd0000 | p;
                address += 8;
                byte[] zeroes = Enumerable.Repeat((byte)0, 8).ToArray();
                while (rom.Read16(address) != 0)
                {
                    rom.WriteArrToROM(zeroes, address);
                    address += 8;
                }
            }
            rom.sd.RemoveAll(cat);
            rom.sd.SaveRbs();
            form.Level_select_Click(0, new EventArgs());
        }

        private void button_center_Click(object sender, EventArgs e)
        {
            var panel = form.GetPanel();
            int panelX = panel.HorizontalScroll.Value;
            int width = panel.Width;
            int xPos = (panelX) + (thisLevel.lvlXBoundStart & 0xffff) + width / 2 + 8;
            Entity entity = (Entity)listBox_entities.SelectedItem;
            entity.x = xPos;
            entity.y = 0x100;
            form.DrawScreen();
        }

        private void checkBox_playerSpawn_CheckedChanged(object sender, EventArgs e)
        {
            Global.playerChecked = checkBox_playerSpawn.Checked;
            form.DrawScreen();
        }

        private void button_typeSelect_Click(object sender, EventArgs e)
        {
            Entity entity = (Entity)listBox_entities.SelectedItem;
            TypeSelect typeSelect = new TypeSelect(rom, entity);

            if (typeSelect.ShowDialog() == DialogResult.OK)
            {
                numericUpDown_entityType.Value = typeSelect.typeSelection;
            }
        }
        private void CheckMiscValues()
        {
            //8088f8
            checkpointMineCartToolStripMenuItem.Checked = rom.Check8BitVal(0x8088f8, ASM.rts);

        }


        private void checkpointMineCartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rom.Check8BitVal(0x8088f8, ASM.rts))
            {
                rom.Write8(0x8088f8, ASM.lda_dp);
            }
            else
            {
                rom.Write8(0x8088f8, ASM.rts);
            }

            CheckMiscValues();

        }

        private void exitEntityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 6a exit
            // 1375 destination
            Entity entity = null;
            foreach (var ent in thisLevel.entities)
            {
                if (ent.wram[0xd45] == 0x6a)
                {
                    entity = ent;
                    break;
                }
            }
            if (entity != null)
            {
                var ekv = rom.GetEntityKeyValue(entity.pointer);
                ExitSelect exitSelect = new ExitSelect(rom, ekv[0x1375].values[0]);
                if (exitSelect.ShowDialog() == DialogResult.OK)
                {
                    int address = ekv[0x1375].address;
                    rom.Write16(address + 2, exitSelect.selection);
                }

            }
        }

        private void mirrorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int xWidth = thisLevel.tilemap.GetLength(0) * 0x20;
            int xStart = thisLevel.lvlXBoundStart & 0xffff;
            int xEnd = thisLevel.lvlXBoundEnd & 0xffff;
            foreach (var ent in thisLevel.entities)
            {
                int dif = ent.x - xStart;
                ent.x = xEnd - dif;
            }
            form.DrawScreen();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            thisLevel = form.thisLevel;

        }
        public void OpenPointsEdit ()
        {
            var curr = (Entity)listBox_entities.SelectedItem;
            if (cpe.Visible)
            {
                cpe.Visible = false;
            }
            if (cpe != null)
            {
                cpe.Close();
            }
            if (curr.wram[0xd45] == 0x57)
            {
                cpe = new CrocPointEdit(rom, curr, form, "Croc");
                cpe.Show();
            }
            if (curr.wram[0xd45] == 0x71)
            {
                if (curr.wram[0x1375] == 0)
                {
                    return;
                }

                cpe = new CrocPointEdit(rom, curr, form, "GnawtyWheel");
                cpe.Show();
            }


        }

        private void drawSpawnBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            drawSpawnBoxToolStripMenuItem.Checked = !drawSpawnBoxToolStripMenuItem.Checked;
            Global.drawSpawnBox = drawSpawnBoxToolStripMenuItem.Checked;
            form.DrawScreen();
        }
        private void XFlipGnawty(Entity curr)
        {
            if (curr.wram[0xd45] != 0x71 || curr.wram[0x1375] == 0)
            {
                //MessageBox.Show("Not Croc");
                return;
            }
            List<GnawtyWheel> xFlipped = new List<GnawtyWheel>();
            GnawtyWheel lastPoint = new GnawtyWheel(curr.x, curr.y);
            int overall = 0;
            foreach (var point in curr.gwPoints)
            {
                overall += point.relX * -2;
                point.x += overall;
            }
            var script = rom.GetEntityKeyValue(curr.pointer);
            int val = script[0x9700].values[0] ^ 0x4000;
            rom.Write16(script[0x9700].address + 2, val);

            //foreach (var point in curr.gwPoints)
            //{
            //    xFlipped.Insert(0, point);
            //}
            //xFlipped.Add(lastPoint);
            //curr.x = xFlipped[0].x;
            //curr.y = xFlipped[0].y;
            //xFlipped = xFlipped.Skip(1).ToList();

            //curr.gwPoints = xFlipped;

        }

        private void xFlipGnawtyWheelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Global.UpdateGnawtyPoints = false;
            var curr = (Entity)listBox_entities.SelectedItem;
            XFlipGnawty(curr);
            form.Level_select_Click(0, new EventArgs());
            Global.UpdateGnawtyPoints = true;
        }

        private void EntityEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cpe != null && cpe.Visible)
            {
                cpe.Visible = false;
            }
        }

        private void bonusExitLeftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bonusExitLeftToolStripMenuItem.Checked = !bonusExitLeftToolStripMenuItem.Checked;
            if (bonusExitLeftToolStripMenuItem.Checked)
            {
                rom.Write8(0xb6c487, 0x30);
                rom.Write16Skip1(0xb6c47a, 0x200);
                rom.Write16Skip1(0xbf91ff, 0xfe00);
            }
            else
            {
                rom.Write8(0xb6c487, 0x10);
                rom.Write16Skip1(0xb6c47a, 0x100);
                rom.Write16Skip1(0xbf91ff, 0x200);
            }
        }

        private void animalsSwapDefaultRunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rom.Read16LDA(0x80873a) == 0x877b)
            {
                rom.Write16Skip1(0x80873a, 0x8725);
            }
            else
            {
                animalsSwapDefaultRunToolStripMenuItem.Checked = !animalsSwapDefaultRunToolStripMenuItem.Checked;
                rom.Write16Skip1(0x80873a, 0x877b);
            }
            if (rom.Read16LDA(0x808746) == 0x877b)
            {
                rom.Write16Skip1(0x808746, 0x8725);
            }
            else
            {
                rom.Write16Skip1(0x808746, 0x877b);
            }
        }

        private void objectMapPointerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EntityEdit_Pointer eep = new EntityEdit_Pointer(rom, Global.levelCode);
            if (eep.ShowDialog() == DialogResult.OK)
            {
                thisLevel = null;
                form.Level_select_Click(0, new EventArgs());
            }
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            int selectedIndex = listBox_entities.SelectedIndex;
            listBox_entities.Font = new Font("Microsoft Sans Serif", vScrollBar_size.Value);
            RefreshEntityListbox();
            listBox_entities.SelectedIndex = selectedIndex;
            label_size.Text = "Size: " + vScrollBar_size.Value.ToString();

        }

        private void sortFromIndexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            thisLevel.OrderEntityListStart(listBox_entities.SelectedIndex);
            form.Level_select_Click(0, new EventArgs());
            form.DrawScreen();
        }

        private void copyEntitiesOverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This copies entities from the another level to current. It does not check if the entities are valid for the other level, so be careful! It also does not copy set entities. Use with caution.", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            LevelIDDisplay levelIDDisplay = new LevelIDDisplay(rom.levelNameByCode.Values.ToArray());
            if (levelIDDisplay.ShowDialog() == DialogResult.OK)
            {
                int selectedLevel = levelIDDisplay.selectedID;
                int tempGlobalID = Global.levelCode;
                Global.levelCode = selectedLevel;
                thisLevel.entities = thisLevel.ScanObjectMap();

                Global.levelCode = tempGlobalID;
                form.Level_select_Click(0, new EventArgs());
            }
        }
    }
    class CommonEntities
    {
        public int type;
        public int pointer;

    }
}
