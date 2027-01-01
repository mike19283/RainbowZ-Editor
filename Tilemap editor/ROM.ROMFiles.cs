using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class ROM
    {
        ROM src;
        public ROM hack;

        List<Mod> asmMods;
        List<Mod> loadedMods; // Mods to current loaded rom

        public void GetDifferences(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            asmMods = new List<Mod>();
            loadedMods = new List<Mod>();

            string loadedPath = sd.Read("File", "Path");

            string srcPath = sd.Read("Dev", "OG");
            string modPath = sd.Read("Dev", "Mod");

            if (File.Exists(srcPath))
            {
                src = new ROM(sd);
                src.rom = File.ReadAllBytes(srcPath).ToList();
            }

            if (File.Exists(modPath))
            {
                hack = new ROM(sd);
                hack.rom = File.ReadAllBytes(modPath).ToList();

            }

            if (src == null || hack == null)
            {
                return;
            }
            Cursor.Current = Cursors.WaitCursor;

            GetAllDifferences();
            GetAllCurrentDifferences();

            asmMods = Condense(asmMods);
            loadedMods = Condense(loadedMods);

            Cursor.Current = Cursors.Default;
        }

        private void GetAllCurrentDifferences()
        {
            loadedMods = new List<Mod>();
            for (int i = 0; i < src.rom.Count && i < rom.Count; i++)
            {
                if (src.rom[i] != rom[i])
                {
                    loadedMods.Add(new Mod(i | 0xc00000));
                }
            }
        }

        private void GetAllDifferences()
        {
            asmMods = new List<Mod>();
            for (int i = 0; i < src.rom.Count && i < hack.rom.Count; i++)
            {
                if (src.rom[i] != hack.rom[i])
                {
                    asmMods.Add(new Mod(i | 0xc00000));
                }
            }
        }
        private List<Mod> Condense(List<Mod> modss)
        {
            List<Mod> @return = new List<Mod>();

            for (int i = 1; i < modss.Count; i++)
            {
                Mod prev = modss[i - 1];
                Mod curr = modss[i];
                int diff = curr.offset - prev.offset + 1;
                if (curr.offset < prev.offset + 0x100 + prev.size)
                {
                    prev.size = diff;
                    modss.RemoveAt(i);
                    i -= 1;
                }
            }
            return modss;
        }
        public void WriteAllFiles()
        {
            // Select save directory
            SaveFileDialog s = new SaveFileDialog();
            s.Title = "Select save directory";

            if (s.ShowDialog() == DialogResult.OK)
            {
                int index = s.FileName.LastIndexOf('\\');
                string name = s.FileName.Substring(index + 1);
                string str = "";
                // Loop through our changes
                for (int i = 0; i < asmMods.Count; i++)
                {
                    string addr = asmMods[i].offset.ToString("x");
                    // Construct toAdd
                    string toAdd = $"\t.addr 0x{addr}\n";
                    var data = hack.ReadSubArray(asmMods[i].offset, asmMods[i].size, hack.rom.ToArray());
                    // Save file
                    System.IO.File.WriteAllBytes($"{s.FileName} {addr}.bin", data);
                    string subfolder = "";
                    toAdd += $"\t.import \"{subfolder}/{name} {addr}.bin\"\n";



                    str += toAdd;
                }
                Clipboard.Clear();
                Clipboard.SetText(str);
            }

        }
        public byte[] WriteMods(byte[] arr)
        {
            if (hack != null)
            {
                foreach (var mod in asmMods)
                {
                    var address = mod.offset;
                    var size = mod.size;
                    var data = hack.ReadSubArray(address, size, hack.rom.ToArray());
                    data.CopyTo(arr,(address & 0x3fffff));

                }
                //foreach (var mod in loadedMods)
                //{
                //    var address = mod.offset;
                //    var size = mod.size;
                //    var data = ReadSubArray(address, size, rom.ToArray());
                //    data.CopyTo(arr, (address & 0x3fffff));

                //}
            }
            return arr;
        }

    }
    public class Mod
    {
        public int offset;
        public int size = 1;

        public Mod(int offset)
        {
            this.offset = offset;
        }
    }

}
