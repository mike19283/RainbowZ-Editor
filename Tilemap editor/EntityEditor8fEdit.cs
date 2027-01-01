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
    public partial class EntityEditor8fEdit : Form
    {
        public int x, y;
        public EntityEditor8fEdit(int x, int y)
        {
            InitializeComponent();
            numericUpDown_x.Value = x;
            numericUpDown_y.Value = y;
        }

        private void button_set_Click(object sender, EventArgs e)
        {
            x = (int)numericUpDown_x.Value;
            y = (int)numericUpDown_y.Value;
            this.DialogResult = DialogResult.OK;
        }
    }
}
