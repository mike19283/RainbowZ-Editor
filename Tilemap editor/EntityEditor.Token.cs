using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class EntityEditor
    {
        int[] tokenAddresses = new int[] { 0xb990c6, 0xb990c8, 0xb990ca, 0xb990cc, };

        private void TokenInit()
        {
            listBox_dest.SelectedIndex = 0;
        }
        private void button_writeToken_Click(object sender, EventArgs e)
        {
            int val = (int)numericUpDown_tokenDest.Value;
            int addr = tokenAddresses[listBox_dest.SelectedIndex];
            rom.Write16(addr, val);

        }
        private void button_token3eSelect_Click(object sender, EventArgs e)
        {
            try
            {
                int s = (int)numericUpDown_tokenDest.Value;
                ExitSelect exitSelect = new ExitSelect(rom, s);
                if (exitSelect.ShowDialog() == DialogResult.OK)
                {
                    numericUpDown_tokenDest.Value = exitSelect.selection;
                }
                //numericUpDown_value1
            }
            catch
            {
                MessageBox.Show("Not valid $3e value.");
            }

        }
        private void listBox_dest_SelectedIndexChanged(object sender, EventArgs e)
        {
            int val = rom.Read16(tokenAddresses[listBox_dest.SelectedIndex]);
            numericUpDown_tokenDest.Value = val;
        }



    }
}
