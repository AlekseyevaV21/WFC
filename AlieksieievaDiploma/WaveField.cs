using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    public class WaveField
    {
        //мое поле WaveCellов 
        public int Width {get;}
        public int Height {get;}
        public WaveCell[,] Grid {get;}

        public WaveField(int width, int height, List<Tile> tiles)
        {
            Width = width;
            Height = height;

            Grid = new WaveCell[width, height];

            List<int> allIds = new List<int>();

            foreach (Tile t in tiles)
            {
                allIds.Add(t.Id);
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Grid[x, y] =
                        new WaveCell(allIds);
                }
            }
        }
    }

}
