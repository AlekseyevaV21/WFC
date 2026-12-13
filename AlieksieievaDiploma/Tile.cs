using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    public class Tile
    {
        public int Id { get; set; }
        public int BaseId { get; set; }
        public int Rotation { get; set; }
        public Bitmap Image { get; set; }
        public int Frequency { get; set; }

        //списки соседей
        public HashSet<int> AllowedTop { get; set; } = new HashSet<int>();
        public HashSet<int> AllowedBottom { get; set; } = new HashSet<int>();
        public HashSet<int> AllowedLeft { get; set; } = new HashSet<int>();
        public HashSet<int> AllowedRight { get; set; } = new HashSet<int>();

        public string TopEdge { get; set; }
        public string BottomEdge { get; set; }
        public string LeftEdge { get; set; }
        public string RightEdge { get; set; }

        public Tile(int id, int baseId, int rotation, Bitmap image)
        {
            Id = id;
            BaseId = baseId;
            Rotation = rotation;
            Image = image;
            Frequency = 1;
        }

        /*public bool IsEqual(Tile other)
        {
            if (Image.Width != other.Image.Width || Image.Height != other.Image.Height)
            {
                return false;
            }

            for (int y = 0; y < Image.Height; y++)
            {
                for (int x = 0; x < Image.Width; x++)
                {
                    if (Image.GetPixel(x, y) != other.Image.GetPixel(x, y))
                    {
                        return false;
                    }
                }
            }

            return true;
        }*/

        /*public bool CanConnect(Tile other, string size)
        {
            return true;
        }*/

        //повороты
        /*
        public Tile Rotate90()
        {
            Bitmap rotated = new Bitmap(Image.Height, Image.Width);

            using (Graphics g = Graphics.FromImage(rotated))
            {
                g.TranslateTransform(rotated.Width/2f, rotated.Height/2f);
                g.RotateTransform(90);
                g.TranslateTransform(-Image.Width/2f, -Image.Height/2f);
                g.DrawImage(Image, 0, 0);
            }

            Tile t = new Tile(Id, rotated);
            t.Frequency = Frequency;

            return t;
        }*/
    }
}
