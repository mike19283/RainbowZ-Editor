using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class MusicImporter : Form
    {
        string[] tracks = new string[]
        {
            "Jungle Groove",
            "Cave Dweller Concert",
            "Misty Menace",
            "Aquatic Ambiance",
            "Mine Cart Madness",
            "Northern Hemispheres",
            "Voices of the Temple",
            "Fear Factory",
            "Life in the Mines",
            "Title",
            "Fanfare Theme",
            "Ice Cave Chant",
            "Simian Segue",
            "Forest Frenzy",
            "The Credits Concerto",
            "Game Over",
            "Bonus Room Blitz",
            "Lost Life",
            "Bonus Win",
            "Treetop Rock",
            "Funky's Fugue",
            "Bad Boss Boogie",
            "Candy's Love Song",
            "Cranky's Theme",
            "Gang-Plank Galleon",
            "Bonus Lose",
            "Level Goal",
        };
        ROM rom;
        List<byte[]> files = new List<byte[]>();
        List<int> waveformIntArr;
        int waveformAddress;

        public MusicImporter(ROM rom)
        {
            InitializeComponent();
            this.rom = rom;
            listBox_trackList.Items.AddRange(tracks);
            listBox_trackList.SelectedIndex = 0;

            string[] fileNames = Directory.GetFiles("Music");
            foreach (var file in fileNames)
            {
                var arr = File.ReadAllBytes(file);
                files.Add(arr);
            }
            fileNames = fileNames.Select(e => e.Split('\\')[1]).ToArray();

            listBox_given.Items.AddRange(fileNames);
            if (fileNames.Length > 0)
            {
                listBox_given.SelectedIndex = 0;
            }
        }

        private void listBox_trackList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int trackNumber = listBox_trackList.SelectedIndex;
            label_trackNumber.Text = trackNumber.ToString("X");
            int offset = rom.OFFSETBYTRACK[listBox_trackList.SelectedItem.ToString()];
            label_offset.Text = offset.ToString("X");
            int size = rom.Read16(offset) + 4;
            label_size.Text = size.ToString("X");
            listBox_given_SelectedIndexChanged(0, new EventArgs());

            LoadWaveforms();
        }

        private void button_import_Click(object sender, EventArgs e)
        {
            int offset = rom.OFFSETBYTRACK[listBox_trackList.SelectedItem.ToString()];
            int size = rom.Read16(offset) + 4;
            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "BIN (*.bin)|*.bin";
            if (d.ShowDialog() == DialogResult.OK)
            {
                var arr = File.ReadAllBytes(d.FileName);
                if (arr.Length > size)
                {
                    if (MessageBox.Show("Input is longer than current. Continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
                    {
                        return;
                    }
                }
                rom.WriteArrToROM(arr, offset);
                listBox_trackList_SelectedIndexChanged(0, new EventArgs());
            }

        }

        private void button_export_Click(object sender, EventArgs e)
        {
            int offset = rom.OFFSETBYTRACK[listBox_trackList.SelectedItem.ToString()];
            int size = rom.Read16(offset) + 4;
            var arr = rom.ReadSubArray(offset, size, rom.rom.ToArray());
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "BIN (*.bin)|*.bin";
            if (save.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllBytes(save.FileName, arr);
            }
        }

        private void button_transfer_Click(object sender, EventArgs e)
        {
            int index = listBox_given.SelectedIndex;
            int offset = rom.OFFSETBYTRACK[listBox_trackList.SelectedItem.ToString()];
            int size = rom.Read16(offset) + 4;

            var arr = files[index];
            if (arr.Length > size)
            {
                if (MessageBox.Show("Input is longer than current. Continue?", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
                {
                    return;
                }
            }
            rom.WriteArrToROM(arr, offset);
            listBox_trackList_SelectedIndexChanged(0, new EventArgs());
            MessageBox.Show("Done.");
        }

        private void listBox_given_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_given.SelectedIndex == -1)
                return;
            int trackNumber = listBox_given.SelectedIndex;
            int size = files[trackNumber].Length;
            label_givenSize.Text = size.ToString("X");
            string temp = listBox_given.SelectedItem.ToString().Split('-')[0];
            //button_transfer.Enabled = (Convert.ToInt32(temp, 16) == trackNumber);
        }

        private void button_beta_Click(object sender, EventArgs e)
        {
            int betaAddress = (int)numericUpDown_beta.Value;
            int size = rom.Read16(betaAddress) + 4;
            var arr = rom.ReadSubArray(betaAddress, size, rom.rom.ToArray());
            int offset = rom.OFFSETBYTRACK[listBox_trackList.SelectedItem.ToString()];

            rom.WriteArrToROM(arr, offset);
            MessageBox.Show("Done");

            listBox_trackList_SelectedIndexChanged(0, new EventArgs());
        }
        private void LoadWaveforms()
        {
            // Address - 0xab20d
            listBox_waveforms.Items.Clear();
            int[] intArr = ReadWaveform(listBox_trackList.SelectedIndex);


            
            string[] arr = intArr.Select(e => e.ToString("X2")).ToArray();
            listBox_waveforms.Items.AddRange(arr);

            listBox_waveforms.SelectedIndex = 0;

        }
        private void RefreshWaveformListbox()
        {
            int index = listBox_waveforms.SelectedIndex;
            listBox_waveforms.Items.Clear();
            listBox_waveforms.Items.AddRange(waveformIntArr.Select(e => e.ToString("X2")).ToArray());
            listBox_waveforms.SelectedIndex = index;
        }
        private int[] ReadWaveform (int track)
        {
            List<int> @return = new List<int>();
            int address = 0xab20d + track * 2;
            address = rom.Read16(address) | 0xa0000;
            waveformAddress = address;
            int val = rom.Read16(address + 0);
            for (int i = 2; val != 0xffff; i += 2)
            {
                @return.Add(val);
                val = rom.Read16(address + i);
            }
            @return.Sort();

            waveformIntArr = @return;

            return @return.ToArray();
        }

        private void button_apply_Click(object sender, EventArgs e)
        {
            int index = listBox_waveforms.SelectedIndex;
            int val = (int)numericUpDown_waveform.Value;
            waveformIntArr[index] = val;
            RefreshWaveformListbox();
        }

        private void listBox_waveforms_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox_waveforms.SelectedIndex;
            int num = waveformIntArr[index];
            numericUpDown_waveform.Value = num;
        }

        private void button_write_Click(object sender, EventArgs e)
        {
            rom.WriteArrOfIntsToROM(waveformIntArr.ToArray(), waveformAddress);
            listBox_trackList_SelectedIndexChanged(0, new EventArgs());
        }
    }
}
