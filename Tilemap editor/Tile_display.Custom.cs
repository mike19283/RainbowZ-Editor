using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    partial class Tile_display
    {
        private void button_flipHorizontally_Click(object sender, EventArgs e)
        {
            thisLevel = form.thisLevel;
            int width = thisLevel.tilemap.GetLength(0);
            int yLimit = thisLevel.tilemap.GetLength(1);
            
            int xStartFlip = 0;
            int yStartFlip = 0;
            switch (thisLevel.levelCode)
            {
                case 6:
                    yStartFlip = 8;
                    break;
                case 0x47:
                case 0x4c:
                    yStartFlip = 8;
                    break;
                case 0xe0:
                case 0xe2:
                case 0xe5:
                    yLimit = 7;
                    break;                    
                case 0x68:
                    yLimit = 8;
                    break;                    
                default:
                    break;
            }
            for (; yStartFlip < yLimit; yStartFlip++)
            {
                xStartFlip = 0;
                int xLength = thisLevel.tilemap.GetLength(0);
                for (; xStartFlip < xLength / 2; xStartFlip++)
                {
                    int xSwap = xLength - xStartFlip - 1;
                    Swap2OnTilemapX(xStartFlip, xSwap, yStartFlip);

                }
                if (xLength % 2 == 1)
                {
                    int mid = (xLength / 2) | 0;
                    thisLevel.tilemap[mid, yStartFlip] ^= 0x4000;
                }

            }
            form.Level_select_Click(0, new EventArgs());
            form.DrawScreen();
        }
        private void Swap2OnTilemapX (int s, int e, int y)
        {
            thisLevel.tilemap[s, y] = thisLevel.tilemap[s, y] ^ thisLevel.tilemap[e, y];
            thisLevel.tilemap[e, y] = thisLevel.tilemap[s, y] ^ thisLevel.tilemap[e, y];
            thisLevel.tilemap[s, y] = thisLevel.tilemap[s, y] ^ thisLevel.tilemap[e, y];
            thisLevel.tilemap[s, y] ^= 0x4000;
            thisLevel.tilemap[e, y] ^= 0x4000;

        }

    }
}
