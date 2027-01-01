using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public class BananaPattern
    {
        ROM rom;
        public Bitmap bmp;
        public List<int> bitPatterns = new List<int>();
        public List<byte> data = new List<byte>();
        public int width;
        public int height;
        public int index;
        public int address;
        public int addresspointer;
        public bool edited = false;

        public int value;

        public BananaPattern (ROM rom, int index, int value, int address, int addresspointer)
        {
            this.rom = rom;
            this.index = index;
            this.value = value; // Value in array
            this.address = address;
            this.addresspointer = addresspointer;
        }
        public override string ToString()
        {
            return (index * 2).ToString("X2");
        }
        public int DataSize ()
        {
            return ((int)(width * height)) / 8 + 1;
        }
        public void SetData()
        {
            data = new List<byte>();
            data.Add((byte)width);
            data.Add((byte)height);
            int dSize = DataSize();
            var arr = rom.ReadSubArray(address + 2, dSize, rom.rom.ToArray());
            data.AddRange(arr.Select(e => (byte)e).ToArray());
        }
        public void Write()
        {
            byte[] dataAsArray = data.Select(e => (byte)e).ToArray();
            address = rom.BANANAPATTERNARRAYSTART + addresspointer;
            rom.WriteArrToROM(dataAsArray, address);
        }
    }
}
