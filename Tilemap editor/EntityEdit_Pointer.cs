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
    public partial class EntityEdit_Pointer : Form
    {
        ROM rom;
        int id;
        int address;
        public EntityEdit_Pointer(ROM rom, int id)
        {
            InitializeComponent();
            this.rom = rom;
            this.id = id;

            address = 0xbd8000 + id * 2;
            int pointer = rom.Read16(address);
            numericUpDown_pointer.Maximum = 0xffff;
            numericUpDown_pointer.Value = pointer;

        }

        private void button_write_Click(object sender, EventArgs e)
        {
            int pointer = (int)numericUpDown_pointer.Value;
            rom.Write16(address, pointer);
            Global.writeEntitiesTemp = false;
            this.DialogResult = DialogResult.OK;

        }
    }
}
