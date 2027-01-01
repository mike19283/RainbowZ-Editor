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
    public partial class EntityEdit_ScriptEdi : Form
    {
        ROM rom;
        public int address;
        DKCLevel thisLevel;
        List<Entity> scriptE = new List<Entity>();
        Form1 form;
        Dictionary<string, string> dict;

        public EntityEdit_ScriptEdi(ROM rom, Dictionary<string, string> dict)
        {
            InitializeComponent();
            this.rom = rom;
            this.dict = dict;
            string[] keys = dict.Keys.ToArray();
            listBox_setList.Items.AddRange(keys);

            listBox_setList.SelectedIndex = 0;

        }

        private void listBox_setList_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox_set.Items.Clear();
            string key = listBox_setList.SelectedItem.ToString();
            string value = dict[key];
            int address = 0xbd0000 | (Convert.ToInt32(value, 16));
            address += 8;
            for (; rom.Read16(address) != 0; address += 8)
            {
                int p = rom.Read16(address + 6);
                int index = rom.objectIndexByCode[p];
                string str = rom.objectStringByIndex[index];
                listBox_set.Items.Add(str);

            }
        }

        private void listBox_setList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            button_select_Click(0, new EventArgs());
        }

        private void listBox_setList_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                button_select_Click(0, new EventArgs());
            }
        }

        private void button_select_Click(object sender, EventArgs e)
        {
            address = Convert.ToInt32(dict[listBox_setList.SelectedItem.ToString()],16);
            this.DialogResult = DialogResult.OK;
        }
    }
}
