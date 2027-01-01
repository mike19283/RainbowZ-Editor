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
    public partial class TypeSelect : Form
    {
        ROM rom;
        Entity entity;
        public int typeSelection;
        bool checkAllow = false;
        public TypeSelect(ROM rom, Entity entity)
        {
            InitializeComponent();
            this.rom = rom;
            this.entity = entity;
            listBox_typeSelect.SelectedIndex = entity.type;
            pictureBox_type.BackColor = Color.Beige;
            radioButton_player.Checked = Global.playerChecked;
            radioButton_camera.Checked = !Global.playerChecked;
        }

        private void listBox_typeSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(512, 512);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                int centerX = 0x180;
                int centerY = 0x100;
                if (entity.sprite != null)
                {
                    g.DrawImage(entity.sprite, centerX - 128, centerY - 128);
                }
                else
                {
                    g.FillRectangle(new SolidBrush(Color.Black), centerX, centerY, 20, 20);
                }
                int x_displacement = centerX;
                int y_displacement = centerY;

                Point width = rom.type_xBounds[listBox_typeSelect.SelectedIndex];
                int dif = Global.playerChecked ? 0x45 : 0;
                int yDif = Global.playerChecked ? 0x45 : 0;

                int xB = width.X - dif;
                int xE = width.Y + dif;
                int xB3 = 0x114 - dif;
                int xE3 = 0x14 + dif;
                int yB = 0;
                int yE = bmp.Height;
                switch (listBox_typeSelect.SelectedIndex)
                {
                    case 6:
                    case 0xf:
                    case 0x10:
                        yB = y_displacement - 0x20 - yDif;
                        yE = y_displacement + 0x100 - yDif;
                        break;
                    default:
                        break;
                }


                SolidBrush solidBrush = new SolidBrush(Color.FromArgb(0x40, 0, 0, 255));
                SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(0x40, 255, 0, 0));
                Pen pen1 = new Pen(Color.Yellow, 5);
                Pen pen2 = new Pen(Color.Green, 2);
                Pen pen3 = new Pen(Color.Red, 2);

                if (xB != 0 && true)
                {

                    int xStart = x_displacement - xB;
                    g.DrawLine(pen1, xStart, y_displacement - 30, xStart, y_displacement + 30);
                    int xEnd = x_displacement + xE;
                    g.DrawLine(pen1, xEnd, y_displacement - 30, xEnd, y_displacement + 30);
                    g.FillRectangle(solidBrush, xStart, yB, xEnd - xStart, yE - yB);

                    g.DrawLine(pen2, xStart, y_displacement - 30, xStart, y_displacement + 30);
                    g.DrawLine(pen2, xEnd, y_displacement - 30, xEnd, y_displacement + 30);

                    if (listBox_typeSelect.SelectedIndex == 3)
                    {
                        g.DrawLine(pen1, x_displacement - xB3, y_displacement - 30, x_displacement - xB3, y_displacement + 30);
                        g.DrawLine(pen1, x_displacement + xE3, y_displacement - 30, x_displacement + xE3, y_displacement + 30);

                        g.DrawLine(pen3, x_displacement - xB3, y_displacement - 30, x_displacement - xB3, y_displacement + 30);
                        g.DrawLine(pen3, x_displacement + xE3, y_displacement - 30, x_displacement + xE3, y_displacement + 30);
                        g.FillRectangle(solidBrush2, xStart + 0xc, yB, xEnd - xStart - 0x18, yE - yB);
                    }

                }


            }

            pictureBox_type.Image = bmp;

            checkAllow = true;
            checkBoxcheckVRAM.Checked = rom.type_VRAMCheck[listBox_typeSelect.SelectedIndex];
            checkAllow = false;
        }

        private void button_confirm_Click(object sender, EventArgs e)
        {
            typeSelection = listBox_typeSelect.SelectedIndex;
            this.DialogResult = DialogResult.OK;

        }

        private void checkBox_byPlayer_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBoxcheckVRAM_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkAllow)
            {
                checkBoxcheckVRAM.Checked = rom.type_VRAMCheck[listBox_typeSelect.SelectedIndex];
            }

        }

        private void radioButton_camera_CheckedChanged(object sender, EventArgs e)
        {
            Global.playerChecked = radioButton_player.Checked;
            listBox_typeSelect_SelectedIndexChanged(0, new EventArgs());

        }

        private void radioButton_player_CheckedChanged(object sender, EventArgs e)
        {
            Global.playerChecked = radioButton_player.Checked;
            listBox_typeSelect_SelectedIndexChanged(0, new EventArgs());
        }
    }
}
