using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class K_Rool_Edit
    {
        private void saveToFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "BIN (*.bin)|*.bin";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var arr = rom.ReadSubArray(customAddress, 0xff7fff - customAddress, rom.rom.ToArray());
                File.WriteAllBytes(dialog.FileName, arr);
            }
        }

        private void importFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            byte[] asmText = Encoding.ASCII.GetBytes("ASMText");
            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "BIN (*.bin)|*.bin";
            //MessageBox.Show("This does not affect any jumps or cannonballs that were in old spots");
            //MessageBox.Show("This also does not affect any changes made in other tools");
            if (d.ShowDialog() == DialogResult.OK)
            {
                var arr = File.ReadAllBytes(d.FileName);
                var parts = Global.SplitArray(arr, "KkrSplit");
                foreach (var part in parts)
                {
                    if (!rom.CheckSignature())
                    {
                        var asm = part.Take(7).ToArray();
                        if (asm.SequenceEqual(asmText))
                        {
                            while (!rom.CheckSignature())
                            {
                                form.LoadSch1eyBins();
                            }
                            continue;

                        }
                    }
                    var address = (part[0] << 16) |
                                  (part[1] << 8) |
                                  (part[2] << 0);
                    var data = part.Skip(3).ToArray();
                    rom.WriteArrToROM(data, address);
                }


                this.DialogResult = DialogResult.OK;

            }
        }
        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
                var arr = GetExportFileKkr();
                Global.SaveArray(arr, "Save K Rool");
        }
        private byte[] GetExportFileKkr ()
        {
            List<byte> @return = new List<byte>();
            var kkrSplit = Encoding.ASCII.GetBytes("KkrSplit");

            if (rom.CheckSignature())
            {
                byte[] asmText = Encoding.ASCII.GetBytes("ASMText");
                @return.AddRange(asmText);
                @return.AddRange(kkrSplit);
            }

            @return.AddRange(rom.ReadSubArrayWithAddress(rom.ENEMYGROUPKKR, 4 * 10, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(customAddress, 0xff7600 - customAddress, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);

            for (int i = 0; i < data.Count; i++)
            {
                var index = data[i];
                if (index.GetTypeNum() == 0x9 || index.GetTypeNum() == 0xb)
                {
                    int address;
                    int bankPointer = 0, pointer = 0, times = 0;
                    int dataSize = 0;
                    for (int j = 0; j < index.kvp.Count; j++)
                    {
                        var kvp = index.kvp[j];
                        if (kvp.key == 0x1491)
                        {
                            bankPointer = kvp.value;
                        }
                        if (kvp.key == 0x145d)
                        {
                            pointer = kvp.value;
                        }
                        if (kvp.key == 0x1341)
                        {
                            times = kvp.value;
                        }

                        if (index.GetTypeNum() == 0x9)
                        {
                            dataSize = 10 * times;
                        }
                        if (index.GetTypeNum() == 0xb)
                        {
                            dataSize = 0x40;
                        }
                    }
                    address = (bankPointer << 16) | (pointer << 0);

                    @return.AddRange(rom.ReadSubArrayWithAddress(address, dataSize, rom.rom.ToArray()));
                    @return.AddRange(kkrSplit);


                }
            }
            //rom.Write16(0xb6e84d, _16bit);
            //rom.Write16(0xb6e852, bank);

            @return.AddRange(rom.ReadSubArrayWithAddress(0xb6e84d, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb6e852, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            AddAddressValues(@return, kkrSplit);

            return @return.ToArray();
        }

        private void AddAddressValues(List<byte> @return, byte[] kkrSplit)
        {
            // Add all addresses

            //const int kkrLeftBounds = 0xb6c9eb;
            //const int kkrRightBounds = 0xb6c9f5;

            //rom.Write16(0xb5fc69, (int)numericUpDown_miscKkrStartX.Value);
            //rom.Write16(0xb5fc6b, (int)numericUpDown_miscKkrStartY.Value);
            //rom.Write16(0xb5fc63, (int)numericUpDown_miscKkrLeap.Value);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb6c9eb, 3, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb6c9f5, 3, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb5fc69, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb5fc6b, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb5fc63, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);

            // Crown distance address
            @return.AddRange(rom.ReadSubArrayWithAddress(0xb5fcb9, 4, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);

            // Room end
            @return.AddRange(rom.ReadSubArrayWithAddress(0xbca796, 2, rom.rom.ToArray()));
            @return.AddRange(kkrSplit);

        }
    }
}
