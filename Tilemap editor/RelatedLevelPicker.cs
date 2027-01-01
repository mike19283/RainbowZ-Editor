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
    public partial class RelatedLevelPicker : Form
    {
        List<LevelAndCode> related;
        public RelatedLevelPicker(List<LevelAndCode> related, int code)
        {
            InitializeComponent();
            this.related = related;
            listBox_relatedLevel.Items.AddRange(related.ToArray());
            listBox_relatedLevel.SelectedIndex = 0;
            for (int i = 0; i < related.Count; i++)
            {
                var r = related[i];
                if (code == r.code)
                {
                    listBox_relatedLevel.SelectedIndex = i;
                }
            }

        }

        private void button_select_Click(object sender, EventArgs e)
        {
            LevelAndCode lac = (LevelAndCode)listBox_relatedLevel.SelectedItem;
            Global.levelCode = lac.code;
            DialogResult = DialogResult.OK;
        }

        private void listBox_relatedLevel_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBox_relatedLevel.SelectedIndex < 0)
                return;
            if (e.Button == MouseButtons.Right)
            {
                button_select_Click(0, new EventArgs());
            }
        }
    }
}
