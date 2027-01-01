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
    public partial class LevelIDDisplay : Form
    {
        public int selectedID
        {
            get
            {
                return (int)numericUpDown_id.Value;
            }
        }

        public LevelIDDisplay(string[] arr)
        {
            InitializeComponent();
            listBox_id.Items.AddRange(arr);
            listBox_id.SelectedIndex = 0;
            textBox_search.Focus();
            textBox_search.Refresh();
            textBox_search.Focus();

        }

        private void listBox_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericUpDown_id.Value = listBox_id.SelectedIndex;
        }

        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < listBox_id.Items.Count; i++)
            {
                if (listBox_id.Items[i].ToString().ToLower().Contains(textBox_search.Text.ToLower()) && listBox_id.Items[i].ToString().ToLower().Contains(textBox_search2.Text.ToLower()) && listBox_id.Items[i].ToString().ToLower().Contains(textBox_search3.Text.ToLower()))
                {
                    listBox_id.SelectedIndex = i;
                    return;
                }
            }
        }

        private void listBox_id_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                DialogResult = DialogResult.OK ;
            }
        }
    }
}
