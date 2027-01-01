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
    public partial class ExitSelect : Form
    {
        ROM rom;
        List<LevelAndCode> allLevels = new List<LevelAndCode>();
        public int selection = 0;
        public ExitSelect(ROM rom, int code)
        {
            InitializeComponent();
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

            numericUpDown_3e.Value = code;

            button_3eLoad_Click(0, new EventArgs());


        }

        private void button_3eLoad_Click(object sender, EventArgs e)
        {
            int levelCode = (int)numericUpDown_3e.Value;
            listBox_3e.SelectedIndex = Global.GetIndexOfCode(allLevels, levelCode);
        }

        private void button_select_Click(object sender, EventArgs e)
        {
            selection = ((LevelAndCode)listBox_3e.SelectedItem).code;
            this.DialogResult = DialogResult.OK;
        }

        private void listBox_3e_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sel = (LevelAndCode)listBox_3e.SelectedItem;
            numericUpDown_3e.Value = sel.code;
        }
    }
}
