using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class Form1
    {
        // function to reverse bits of a number 
        public int reverseBitsCF(int n, int bits)
        {
            int rev = 0;

            // traversing bits of 'n'  
            // from the right 
            while (bits-- > 0)
            {

                // if current bit is '1' 
                if ((int)(n & 1) == 1)
                    rev ^= 1;

                // bitwise right shift  
                //'n' by 1 
                n >>= 1;
                // bitwise left shift  
                // 'rev' by 1 
                rev <<= 1;
            }
            // required number 
            return rev;
        }
        private void flipFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlipSizeAtOffset(rom.ALPHABETINSTAGEOFFSET, rom.ALPHABETINSTAGESIZE);
            MessageBox.Show("Mirrored");
        }

        private void FlipSizeAtOffset(int OFFSET, int SIZE)
        {
            var alpha = rom.ReadSubArray(OFFSET, SIZE * 0x10, rom.rom.ToArray());
            List<int> newArr = new List<int>();
            for (int i = 0; i < SIZE * 0x10; i += 0x10)
            {
                for (int j = 0; j < 0x10; j += 2)
                {
                    int lo = alpha[i + j + 0];
                    int hi = alpha[i + j + 1];
                    lo = reverseBitsCF(lo, 8);
                    hi = reverseBitsCF(hi, 8);
                    int val = lo + hi * 0x100;
                    newArr.Add(val);

                }
            }
            rom.WriteArrOfIntsToROM(newArr.ToArray(), rom.ALPHABETINSTAGEOFFSET);
        }
    }
}
