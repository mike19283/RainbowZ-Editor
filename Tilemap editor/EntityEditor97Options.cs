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
    public partial class EntityEditor97Options : Form
    {
        public int oamAttr = 0;

        public EntityEditor97Options(int oam)
        {
            InitializeComponent();
            checkBox_yFlip.Checked = ((oam & 0x8000) > 0);
            checkBox_xFlip.Checked = ((oam & 0x4000) > 0);
            checkBox_priority2.Checked = ((oam & 0x2000) > 0);
            checkBox_priority1.Checked = ((oam & 0x1000) > 0);
        }

        private void button_setOAM_Click(object sender, EventArgs e)
        {
            oamAttr = 0 |
                ((checkBox_priority1.Checked ? 0x1000 : 0)) |
                ((checkBox_priority2.Checked ? 0x2000 : 0)) |
                ((checkBox_xFlip.Checked ? 0x4000 : 0)) |
                ((checkBox_yFlip.Checked ? 0x8000 : 0));
            this.DialogResult = DialogResult.OK;
    } }
}
