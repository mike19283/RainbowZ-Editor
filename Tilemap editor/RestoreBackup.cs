using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class RestoreBackup : Form
    {
        StoredData sd;
        ROM rom;
        List<FileBackups> backups;
        public RestoreBackup(StoredData sd, ROM rom)
        {
            this.sd = sd;
            this.rom = rom;
            InitializeComponent();

            Populate(sd, rom);
        }

        private void Populate(StoredData sd, ROM rom)
        {
            listBox_backups.Items.Clear();

            try
            {
                string folderName = "Backup Version\\" + rom.backupFileName + "\\";
                var fullPaths = Directory.GetFiles(folderName).ToArray();
                backups = new List<FileBackups>();
                for (int i = 0; i < fullPaths.Length; i++)
                {
                    FileBackups local = new FileBackups(fullPaths[i]);
                    backups.Add(local);
                }
            }
            catch
            {
                backups = new List<FileBackups>();
            }
            try
            {
                ReformatBackups();

                //backups = backups.OrderByDescending(e => DateTime.Parse(e.display).Year).ThenByDescending(e => DateTime.Parse(e.display).Month).ThenByDescending(e => DateTime.Parse(e.display).Day).ThenByDescending(e => DateTime.Parse(e.display).Hour).ThenByDescending(e => DateTime.Parse(e.display).Minute).ThenByDescending(e => DateTime.Parse(e.display).Second).ToList();
                backups = backups.OrderByDescending(e => DateTime.Parse(e.display)).ToList();
                List<FileBackups> sorted = new List<FileBackups>();
                List<DateTime> dates = backups.Select(e => DateTime.Parse(e.display)).ToList();
                // DEBUG
                dates = dates.OrderByDescending(e => e.Year).ThenByDescending(e => e.Month).ThenByDescending(e => e.Day).ThenByDescending(e => e.Hour).ThenByDescending(e => e.Minute).ThenByDescending(e => e.Second).ToList();
            }
            catch { }
            listBox_backups.Items.AddRange(backups.ToArray());
            listBox_backups.SelectedIndex = backups.Count > 0 ? 0 : -1;
        }

        private void ReformatBackups()
        {
            for (int i = 0; i < backups.Count; i++)
            {
                string str = backups[i].display;
                int firstSpace = backups[i].display.IndexOf(' ');
                int lastSpace = backups[i].display.LastIndexOf(' ');
                string start = str.Substring(0, firstSpace).Trim();
                string mid = str.Substring(firstSpace + 1, lastSpace - firstSpace).Trim();
                string end = str.Substring(lastSpace).Trim();
                mid = mid.Replace(' ', ':');
                string res = $"{start} {mid} {end}";
                backups[i].display = res;
            }
        }

        private void button_restore_Click(object sender, EventArgs e)
        {
            if (listBox_backups.SelectedIndex < 0)
                return;
            try
            {
                int index = listBox_backups.SelectedIndex;
                var file = backups[index].path;
                
                byte[] data = File.ReadAllBytes(file);
                rom.rom = data.ToList();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
            }
        }

        private void listBox_backups_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                button_restore_Click(0, new EventArgs());
            }
        }

        private void listBox_backups_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            button_restore_Click(0, new EventArgs());

        }
    }
    public class FileBackups
    {
        public string path;
        public string display;

        public FileBackups(string path)
        {
            this.path = path;
            this.display = Global.FileNameParse(path);

        }
        public override string ToString()
        {
            return display;
        }
    }
}
