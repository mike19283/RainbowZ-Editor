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
    public partial class CrocPointEdit : Form
    {
        ROM rom;
        Entity curr;
        Form1 form;
        bool first = true;
        string type;

        public CrocPointEdit()
        {
            InitializeComponent();


        }

        public CrocPointEdit(ROM rom, Entity curr, Form1 form, string type)
        {
            InitializeComponent();
            this.type = type;
            if (type == "GnawtyWheel")
            {
                GnawtyWheelEdit(rom, curr, form);
                return;
            }

            this.rom = rom;
            this.curr = curr;
            this.form = form;

            numericUpDown_loopTo.Value = curr.crocLoopTo;

            // Activation 2
            groupBox2.Visible = curr.wram[0x1491] != 0;
            label7.Visible = curr.wram[0x1491] != 0;
            numericUpDown_activation2.Visible = curr.wram[0x1491] != 0;
            
            numericUpDown_activation.Value = curr.crocActivation;
            checkBox_loop.Checked = curr.crocLoop;
            listBox_crocPointsOG.Items.AddRange(curr.crocPoints.ToArray());
            RefreshListbox(curr);
            listBox_crocPointsOG.Enabled = false;
            listBox_crocPointsNew.SelectedIndex = 0;

            if ((curr.crocSpawnDirection & 0x8000) > 0)
            {
                if ((curr.crocSpawnDirection & 1) != 1)
                    radioButton_u.Checked = true;
                else
                    radioButton_d.Checked = true;

            }
            else
            {
                if ((curr.crocSpawnDirection & 1) == 1)
                    radioButton_l.Checked = true;
                else
                    radioButton_r.Checked = true;
            }


            if ((curr.crocSpawnDirection2 & 0x8000) > 0)
            {
                if ((curr.crocSpawnDirection2 & 1) != 1)
                    radioButton_u2.Checked = true;
                else
                    radioButton_d2.Checked = true;

            }
            else
            {
                if ((curr.crocSpawnDirection2 & 1) == 1)
                    radioButton_l2.Checked = true;
                else
                    radioButton_r2.Checked = true;
            }
        }

        private void RefreshListbox(Entity curr)
        {
            if (type == "GnawtyWheel")
            {
                RefreshListboxGW(curr);
                return;
            }
            listBox_crocPointsNew.Items.Clear();
            listBox_crocPointsNew.Items.AddRange(curr.crocPoints.ToArray());
        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            if (type == "GnawtyWheel")
            {
                button_apply_Click_gw(0, new EventArgs());
                return;
            }
            int index = listBox_crocPointsNew.SelectedIndex;
            curr.crocPoints[index].x = (int)numericUpDown_x.Value;
            curr.crocPoints[index].y = (int)numericUpDown_y.Value;

            int spawn = 0;
            if (radioButton_u.Checked)
                spawn = 0x8000;
            else if (radioButton_d.Checked)
                spawn = 0x8001;
            else if (radioButton_r.Checked)
                spawn = 0x0000;
            else if (radioButton_l.Checked)
                spawn = 0x0001;

            int spawn2 = 0;
            if (radioButton_u2.Checked)
                spawn2 = 0x8000;
            else if (radioButton_d2.Checked)
                spawn2 = 0x8001;
            else if (radioButton_r2.Checked)
                spawn2 = 0x0000;
            else if (radioButton_l2.Checked)
                spawn2 = 0x0001;
            curr.crocSpawnDirection = spawn;
            curr.crocSpawnDirection2 = spawn2;
            curr.crocActivation = (int)numericUpDown_activation.Value;
            curr.crocLoopTo = (int)numericUpDown_loopTo.Value;

            RefreshListbox(curr);
            form.DrawScreen();
            listBox_crocPointsNew.SelectedIndex = 0;
        }

        private void listBox_crocPointsNew_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (type == "GnawtyWheel")
            {
                listBox_crocPointsNew_SelectedIndexChanged_gw(0, new EventArgs());
                return;
            }

            var curr = (CrocPoint)listBox_crocPointsNew.SelectedItem;
            listBox_crocPointsOG.SelectedIndex = listBox_crocPointsNew.SelectedIndex;

            if (curr.x < 0) numericUpDown_x.Value = 0;
            else if (curr.x > 0xffff) numericUpDown_x.Value = 0xffff;
            else numericUpDown_x.Value = curr.x;
            if (curr.y < 0) numericUpDown_y.Value = 0;
            else if (curr.y > 0xffff) numericUpDown_y.Value = 0xffff;
            else numericUpDown_y.Value = curr.y;

            label_address.Text = curr.address.ToString("X");
        }

        private void checkBox_loop_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_loop.Checked && !first)
                MessageBox.Show("WARNING!! You may be overwriting important data");
            first = false;
        }
    }
}
