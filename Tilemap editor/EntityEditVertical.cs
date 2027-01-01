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
    public partial class EntityEditVertical : Form
    {
        ROM rom;
        DKCLevel thisLevel;
        Form1 form;
        int layer;
        CrocPointEdit cpe = new CrocPointEdit();

        public EntityEditVertical(DKCLevel thisLevel, ROM rom, Form1 form, int layer)
        {
            InitializeComponent();
            this.Text += $" Layer {layer}";
            this.thisLevel = thisLevel;
            this.rom = rom;
            this.form = form;
            this.layer = layer;

            var lay = thisLevel.verticalLayers[layer];
            listBox_entities.Items.AddRange(lay.entities.ToArray());
            listBox_entities.SelectedIndex = 0;

            timer1.Enabled = true;

            forRainbowMarioToolStripMenuItem.Checked = rom.CheckMario();
        }

        private void listBox_entities_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (var l in thisLevel.verticalLayers)
            {
                foreach (var ent in l.entities)
                {
                    ent.selected = false;
                }
            }
            if (cpe.Visible)
            {
                cpe.Visible = false; 
            }
            OpenPointsEdit();
            //crocPointsEditToolStripMenuItem_Click(0, new EventArgs());

            var entity = (Entity)listBox_entities.SelectedItem;
            entity.selected = true;
            numericUpDown_entityType.Value = entity.type;
            numericUpDown_entityX.Value = entity.x;
            numericUpDown_entityY.Value = entity.y;
            numericUpDown_entityPointer.Value = entity.pointer;
            button_openPalette.Enabled = entity.palettePointer != 0;
        }

        private void button_selectEntity_Click(object sender, EventArgs e)
        {
            Popup pop = new Popup(rom, (int)numericUpDown_entityPointer.Value);
            if (pop.ShowDialog() == DialogResult.OK)
            {
                string select = pop.@object;
                int index = rom.objectIndexByString[select];
                int pointer = rom.objectCodeByIndex[index];
                numericUpDown_entityPointer.Value = pointer;
                RainbowMario();
            }

        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;
            entity.type = (int)numericUpDown_entityType.Value;
            entity.x = (int)numericUpDown_entityX.Value;
            entity.y = (int)numericUpDown_entityY.Value;
            entity.pointer = (int)numericUpDown_entityPointer.Value;
            form.DrawScreen();
            int index = listBox_entities.SelectedIndex;
            listBox_entities.Items.Clear();
            listBox_entities.Items.AddRange(thisLevel.verticalLayers[layer].entities.ToArray());
            listBox_entities.SelectedIndex = index;
        }

        private void button_editor_Click(object sender, EventArgs e)
        {
            EntityEditor editor = new EntityEditor(rom, (int)numericUpDown_entityPointer.Value);

            editor.ShowDialog();
        }

        private void listBox_entities_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            button_editor_Click(0, new EventArgs());
        }


        private void listBox_entities_MouseDown(object sender, MouseEventArgs e)
        {
            if (((MouseEventArgs)e).Button == MouseButtons.Right)
            {
                button_editor_Click(0, new EventArgs());

            }

        }

        public void SelectEntity(int num)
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

        private void button_getAddress_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;
            int addr = entity.address;
            addr &= (addr > 0x7fffff ? 0x3fffff : 0xffffff);
            string str = addr.ToString("X");
            Clipboard.Clear();
            Clipboard.SetText(str); 
            Clipboard.SetText(str); 
            Clipboard.SetText(str); 
        }
        public int GetListboxSize() => listBox_entities.Items.Count;
        public void MoveEntity(Entity edit, List<VerticalLayer> editVList)
        {
            int index = 0;
            int layer = edit.layer;
            var lists = editVList.Where((e, i) => e.index < layer).ToArray();
            foreach (var l in lists)
            {
                index += l.entities.Count;
            }
            index = edit.local - index - 1;

            listBox_entities.Items[index] = edit;

            numericUpDown_entityX.Value = edit.x;
            numericUpDown_entityY.Value = edit.y;
        }

        private void button_openPalette_Click(object sender, EventArgs e)
        {
            var entity = (Entity)listBox_entities.SelectedItem;
            int x = entity.palettePointer;
            Palette_Editor pEdit = new Palette_Editor(rom, rom.sd, x, false);
            pEdit.ClickGetPalette();
            pEdit.ShowDialog();

        }

        private void checkBox_playerSpawn_CheckedChanged(object sender, EventArgs e)
        {
            Global.playerChecked = checkBox_playerSpawn.Checked;
            form.DrawScreen();
        }

        private void mirrorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Global.UpdateCrocPoints = false;
            int xWidth = thisLevel.tilemap.GetLength(0) * 0x20;
            var entities = thisLevel.verticalLayers[layer].entities;
            if (layer == 0)
            {
                entities = entities.Skip(1).ToList();
            }
            foreach (var ent in entities)
            {
                int dif = xWidth - ent.x;
                ent.x = dif;
            }
            foreach ( var curr in thisLevel.verticalLayers[layer].entities)
            {
                //FlipCroc(curr);
            }
            form.Level_select_Click(0, new EventArgs());
            Global.UpdateCrocPoints = true;
        }

        private void button_flipVertical_Click(object sender, EventArgs e)
        {
            var curr = (Entity)listBox_entities.SelectedItem;
            FlipCroc(curr);
            form.Level_select_Click(0, new EventArgs());

        }
        private void FlipCroc (Entity curr)
        {
            if (curr.wram[0xd45] != 0x57)
            {
                //MessageBox.Show("Not Croc");
                return;
            }
            List<CrocPoint> yFlipped = new List<CrocPoint>();
            CrocPoint lastPoint = new CrocPoint(curr.x, curr.y);
            int overall = 0;
            foreach (var point in curr.crocPoints)
            {
                overall += point.relX * -2;
                point.x += overall;
            }
            foreach (var croc in curr.crocPoints)
            {
                yFlipped.Insert(0, croc);
            }
            yFlipped.Add(lastPoint);
            curr.x = yFlipped[0].x;
            curr.y = yFlipped[0].y;
            yFlipped = yFlipped.Skip(1).ToList();

            curr.crocPoints = yFlipped;

        }

        private void crocPointsEditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var curr = (Entity)listBox_entities.SelectedItem;
            if (cpe.Visible)
            {
                cpe.Visible = false;
            }
            if (curr.wram[0xd45] != 0x57)
            {
                return;
            }
            cpe = new CrocPointEdit(rom, curr, form, "Croc");
            cpe.Show();
        }
        public void OpenPointsEdit()
        {
            var curr = (Entity)listBox_entities.SelectedItem;
            if (cpe.Visible)
            {
                cpe.Visible = false;
            }
            if (curr.wram[0xd45] == 0x57)
            {
                cpe = new CrocPointEdit(rom, curr, form, "Croc");
                cpe.Show();
            }
            if (curr.wram[0xd45] == 0x71)
            {
                cpe = new CrocPointEdit(rom, curr, form, "GnawtyWheel");
                cpe.Show();
            }


        }


        private void EntityEditVertical_FormClosing(object sender, FormClosingEventArgs e)
        {
            cpe.Close();
        }

        private void button_flipAll_Click(object sender, EventArgs e)
        {
            foreach (var layer in thisLevel.verticalLayers)
            {
                foreach (var ent in layer.entities)
                {
                    FlipCroc(ent);
                }
            }

            form.Level_select_Click(0, new EventArgs());

        }

        private void button_mirroorAllLayers_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < thisLevel.verticalLayers.Count - 1; i++)
            {
                thisLevel.verticalLayers[i].x = 0x800 - thisLevel.verticalLayers[i].x;
            }

            thisLevel.WriteLayersToROM();
            form.Level_select_Click(0, new EventArgs());

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            thisLevel = form.thisLevel;

        }
    }
}

