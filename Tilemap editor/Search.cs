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
    public partial class Search : Form
    {
        Form1 form;
        int itemCode;
        ROM rom;
        public Search(Form1 form, int itemCode, ROM rom)
        {
            InitializeComponent();
            this.form = form;
            this.itemCode = itemCode;
            this.rom = rom;

            this.Text = "Search: " + itemCode.ToString("X");
            var x = FindSearched();
            listBox_found.Items.AddRange(x);
            if (listBox_found.Items.Count > 0)
            {
                listBox_found.SelectedIndex = 0;
            }
        }
        public SearchedItem[] FindSearched ()
        {
            List<SearchedItem> @return = new List<SearchedItem>();
            for (int i = 1; i < 0xe6; i++)
            {
                int pointer = rom.Read16(0x3d8000 + i * 2) | 0xbd0000;
                string name = rom.levelNameByCode[i];
                if (SearchLevel(pointer) && !name.Contains("from Bonus") && !name.Contains("warp") && !name.Contains("from"))
                {
                    @return.Add(new SearchedItem(i, rom));
                }



            }
            return @return.ToArray();

        }
        private bool SearchLevel (int pointer)
        {
            for (int i = pointer; rom.Read16(i) != 0; i += 8)
            {
                // If type 5, search in there
                int type = rom.Read16(i + 0);
                int search = rom.Read16(i + 6);
                if (type == 5)
                {
                    int newPointer = 0xbd0000 | search;
                    if (SearchLevel(newPointer))
                    {
                        return true;
                    }
                }
                if (search == itemCode)
                {
                    return true;
                }
            }
            return false;
        }

        private void button_goto_Click(object sender, EventArgs e)
        {
            SearchedItem searchedItem = (SearchedItem)listBox_found.SelectedItem;
            MessageBox.Show(searchedItem.levelCode.ToString("X"));
        }
    }
    public class SearchedItem
    {
        public int levelCode { get; private set; }
        ROM rom;

        public SearchedItem (int levelCode, ROM rom)
        {
            this.levelCode = levelCode;
            this.rom = rom;
        }

        public override string ToString()
        {
            string str = rom.levelNameByCode[levelCode];
            str = str.Split('(')[0];
            return str;
        }
    }
}
