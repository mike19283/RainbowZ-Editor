using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    public class DirectBitmap : IDisposable
    {
        public Bitmap Bitmap { get; private set; }
        public Int32[] Bits { get; private set; }
        public bool Disposed { get; private set; }
        public int Height { get; private set; }
        public int Width { get; private set; }

        protected GCHandle BitsHandle { get; private set; }

        public DirectBitmap(int width, int height)
        {
            Width = width;
            Height = height;
            Bits = new Int32[width * height];
            BitsHandle = GCHandle.Alloc(Bits, GCHandleType.Pinned);
            Bitmap = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, BitsHandle.AddrOfPinnedObject());
        }
        public DirectBitmap(Bitmap bmp)
        {
            int width = bmp.Width;
            int height = bmp.Height;
            Width = width;
            Height = height;
            Bits = new Int32[width * height];
            BitsHandle = GCHandle.Alloc(Bits, GCHandleType.Pinned);
            Bitmap = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, BitsHandle.AddrOfPinnedObject());

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color clr = bmp.GetPixel(x, y);
                    SetPixel(x, y, clr);
                }
            }

        }


        public void SetPixel(int index, Color colour)
        {
            Bits[index] = colour.ToArgb();
        }
        public void SetPixel(int x, int y, Color colour)
        {
            int index = x + (y * Width);
            int col = colour.ToArgb();

            Bits[index] = col;
        }

        public Color GetPixel(int x, int y)
        {
            int index = x + (y * Width);
            int col = Bits[index];
            Color result = Color.FromArgb(col);

            return result;
        }

        public void Dispose()
        {
            if (Disposed) return;
            Disposed = true;
            Bitmap.Dispose();
            BitsHandle.Free();
        }
        public void FlipX()
        {
            for (int y = 0; y * Width < Bits.Length; y++)
            {
                for (int x = 0; x < Width / 2; x++)
                {
                    int start = y * Width + x;
                    int end = y * Width + Width - x - 1;

                    Bits[start] ^= Bits[end];
                    Bits[end] ^= Bits[start];
                    Bits[start] ^= Bits[end];
                }
            }
        }
        public void FlipY()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Bits.Length; y += Width)
                {
                    int start = x + y;
                    int end = Bits.Length - Width + x - y * Width;

                    Bits[start] ^= Bits[end];
                    Bits[end] ^= Bits[start];
                    Bits[start] ^= Bits[end];
                }
            }
        }
        public static DirectBitmap Clone(DirectBitmap bmp)
        {
            return new DirectBitmap(bmp.Bitmap);

        }
    }
}
