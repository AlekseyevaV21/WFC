using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static AlieksieievaDiploma.WFCSolver;

namespace AlieksieievaDiploma
{
    public class TileExtractor
    {
        public List<Tile> Extract(Bitmap source, int tileSize)
        {
            List<Tile> baseTiles = ExtractBaseTiles(source, tileSize);
            List<Tile> allTiles = GenerateRotations(baseTiles);

            BuildAdjacencyRules(allTiles);

            return allTiles;
        }

        //ориги
        private List<Tile> ExtractBaseTiles(Bitmap source, int tileSize)
        {
            List<Tile> tiles = new();

            int nextId = 0;

            int tilesX = source.Width / tileSize;
            int tilesY = source.Height / tileSize;

            for (int ty = 0; ty < tilesY; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    Bitmap bmp = new Bitmap(tileSize, tileSize);

                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.DrawImage(source, new Rectangle(0, 0, tileSize, tileSize), new Rectangle(tx * tileSize, ty * tileSize, tileSize, tileSize), GraphicsUnit.Pixel
                        );
                    }

                    Tile existing = tiles.FirstOrDefault(t => BitmapsEqual(t.Image, bmp));

                    if (existing != null)
                    {
                        existing.Frequency++;
                        bmp.Dispose();
                    }
                    else
                    {
                        tiles.Add(new Tile(nextId, nextId, 0, bmp));
                        nextId++;
                    }
                }
            }

            return tiles;
        }
        //правила для оригиналов
        /*private void BuildAdjacencyRules(List<Tile> baseTiles, Bitmap source, int tileSize)
        {
            int tilesX = source.Width / tileSize;
            int tilesY = source.Height / tileSize;

            Tile[,] map = new Tile[tilesX, tilesY];

            for (int y = 0; y < tilesY; y++)
            {
                for (int x = 0; x < tilesX; x++)
                {
                    Bitmap bmp = new Bitmap(tileSize, tileSize);

                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.DrawImage(source, new Rectangle(0, 0, tileSize, tileSize), new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize), GraphicsUnit.Pixel);
                    }

                    map[x, y] = baseTiles.First(t => BitmapsEqual(t.Image, bmp));
                    bmp.Dispose();
                }
            }

            for (int y = 0; y < tilesY; y++)
            {
                for (int x = 0; x < tilesX; x++)
                {
                    Tile current = map[x, y];

                    if (x > 0)
                        current.AllowedLeft.Add(map[x - 1, y].Id);

                    if (x < tilesX - 1)
                        current.AllowedRight.Add(map[x + 1, y].Id);

                    if (y > 0)
                        current.AllowedTop.Add(map[x, y - 1].Id);

                    if (y < tilesY - 1)
                        current.AllowedBottom.Add(map[x, y + 1].Id);
                }
            }
        }*/
        private void BuildAdjacencyRules(List<Tile> tiles)
        {
            foreach (Tile tile in tiles)
            {
                tile.AllowedTop.Clear();
                tile.AllowedBottom.Clear();
                tile.AllowedLeft.Clear();
                tile.AllowedRight.Clear();
            }
            foreach (Tile tile in tiles)
            {
                tile.TopEdge = GetTopEdge(tile.Image);
                tile.BottomEdge = GetBottomEdge(tile.Image);
                tile.LeftEdge = GetLeftEdge(tile.Image);
                tile.RightEdge = GetRightEdge(tile.Image);
            }

            foreach (Tile a in tiles)
            {
                foreach (Tile b in tiles)
                {
                    // A справа от B
                    if (a.RightEdge == b.LeftEdge)
                    {
                        a.AllowedRight.Add(b.Id);
                    }

                    // A слева от B
                    if (a.LeftEdge == b.RightEdge)
                    {
                        a.AllowedLeft.Add(b.Id);
                    }

                    // A сверху от B
                    if (a.TopEdge == b.BottomEdge)
                    {
                        a.AllowedTop.Add(b.Id);
                    }

                    // A снизу от B
                    if (a.BottomEdge == b.TopEdge)
                    {
                        a.AllowedBottom.Add(b.Id);
                    }
                }
            }

            foreach (Tile t in tiles)
            {
                Console.WriteLine(
                    $"Tile {t.Id}: " +
                    $"Top={t.AllowedTop.Count} " +
                    $"Bottom={t.AllowedBottom.Count} " +
                    $"Left={t.AllowedLeft.Count} " +
                    $"Right={t.AllowedRight.Count}"
                );
            }
        }

        //повороты
        private List<Tile> GenerateRotations(List<Tile> baseTiles)
        {
            List<Tile> result = new();

            Dictionary<(int baseId, int rot), Tile> lookup = new();

            int nextId = 0;
            //варианті
            foreach (Tile baseTile in baseTiles)
            {
                List<Bitmap> generated = new();

                for (int rot = 0; rot < 4; rot++)
                {
                    int angle = rot * 90;
                    Bitmap rotated = RotateBitmap(baseTile.Image, angle);
                    bool duplicate = generated.Any(img => BitmapsEqual(img, rotated));

                    if (duplicate)
                    {
                        rotated.Dispose();
                        continue;
                    }

                    generated.Add(rotated);

                    Tile variant = new Tile(nextId++, baseTile.Id, angle, rotated);
                    variant.Frequency = baseTile.Frequency;

                    result.Add(variant);
                }
            }
            return result;
        }
        //правила для поворота
        private Bitmap RotateBitmap(Bitmap bmp, float angle)
        {
            Bitmap rotated = (Bitmap)bmp.Clone();

            switch ((int)angle)
            {
                case 90:
                    rotated.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;
                case 180:
                    rotated.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    break;
                case 270:
                    rotated.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    break;
            }

            return rotated;
        }
        private bool BitmapsEqual(Bitmap a, Bitmap b)
        {
            if (a.Width != b.Width || a.Height != b.Height)
            {
                return false;
            }
            for (int y = 0; y < a.Height; y++)
            {
                for (int x = 0; x < a.Width; x++)
                {
                    if (a.GetPixel(x, y) != b.GetPixel(x, y))
                    { 
                        return false; 
                    }
                }
            }
            return true;
        }

        private string GetTopEdge(Bitmap bmp)
        {
            StringBuilder sb = new();

            for (int x = 0; x < bmp.Width; x++)
            {
                sb.Append(bmp.GetPixel(x, 0).ToArgb());
                sb.Append(",");
            }

            return sb.ToString();
        }
        private string GetBottomEdge(Bitmap bmp)
        {
            StringBuilder sb = new StringBuilder();

            int y = bmp.Height - 1;

            for (int x = 0; x < bmp.Width; x++)
            {
                sb.Append(bmp.GetPixel(x, y).ToArgb());
                sb.Append(",");
            }

            return sb.ToString();
        }
        private string GetLeftEdge(Bitmap bmp)
        {
            StringBuilder sb = new StringBuilder();

            for (int y = 0; y < bmp.Height; y++)
            {
                sb.Append(bmp.GetPixel(0, y).ToArgb());
                sb.Append(",");
            }

            return sb.ToString();
        }
        private string GetRightEdge(Bitmap bmp)
        {
            StringBuilder sb = new StringBuilder();

            int x = bmp.Width - 1;

            for (int y = 0; y < bmp.Height; y++)
            {
                sb.Append(bmp.GetPixel(x, y).ToArgb());
                sb.Append(",");
            }

            return sb.ToString();
        }
    }
}
