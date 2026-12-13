using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    public class WFCSolver
    {
        public enum DirectionType
        {
            Up,
            Down,
            Left,
            Right
        }
        public struct Direction
        {
            public int dx;
            public int dy;
            public DirectionType type;

            public Direction(int dx, int dy, DirectionType type)
            {
                this.dx = dx;
                this.dy = dy;
                this.type = type;
            }
        }

        private readonly Direction[] directions =
        {
            new Direction(0, -1, DirectionType.Up),
            new Direction(0, 1, DirectionType.Down),
            new Direction(-1, 0, DirectionType.Left),
            new Direction(1, 0, DirectionType.Right),
        };

        private List<Tile> tiles;
        private Dictionary<int, Tile> tileDict;
        private WaveField field;
        private Random random = new Random();
        private Stack<SolverState> history = new Stack<SolverState>();

        Queue<(int x, int y)> queue = new Queue<(int x, int y)>();

        public event Action<WaveField> StateChanged;

        public WFCSolver(List<Tile> tiles, int width, int height)
        {
            this.tiles = tiles;
            field = new WaveField(width, height, tiles);
            tileDict = tiles.ToDictionary(t => t.Id);
        }

        //Запускаем
        public WaveField Run()
        {
            while (!IsFinished())
            {
                try
                {
                    var cellInfo = FindLowestEntropyCell();

                    if (cellInfo == null)
                    {
                        break;
                    }

                    Collapse(cellInfo.Value.x, cellInfo.Value.y, cellInfo.Value.cell);
                    NotifyStateChanged();
                    Propagate();
                    NotifyStateChanged();
                }
                catch
                {
                    bool success = Backtrack();

                    if (!success)
                    {
                        return null;
                    }
                }
            }
            return field;
        }

        //Наводим безпорядки хаосом (енропия)
        //ищу клетку, которая не коллапснутая и с мин ентропией
        private (int x, int y, WaveCell cell)? FindLowestEntropyCell()
        {
            double bestEntropy = double.MaxValue;
            List<(int x, int y, WaveCell cell)> candidates = new List<(int, int, WaveCell)>(); ;

            for (int y = 0; y < field.Height; y++)
            {
                for (int x = 0; x < field.Width; x++)
                {
                    WaveCell cell = field.Grid[x, y];

                    if (cell.IsCollapsed)
                    {
                        continue;
                    }

                    double entropy = CalculateEntropy(cell);
                 
                    entropy += random.NextDouble() * 0.0001; //шум

                    if (entropy < bestEntropy)
                    {
                        bestEntropy = entropy;
                        candidates.Clear();
                        candidates.Add((x, y, cell));
                    }
                    else if (Math.Abs(entropy - bestEntropy) < 0.0001)
                    {
                        candidates.Add((x, y, cell));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                return null;
            }

            return candidates[random.Next(candidates.Count)];
        }
        //навожу рандома
        private int Collapse(int x, int y, WaveCell cell)
        {
            if (cell.PossibleTiles.Count == 0)
            {
                throw new Exception("Contradiction");
            }


            List<Tile> possible = cell.PossibleTiles.Select(id => tileDict[id]).ToList();
            int totalWeight = possible.Sum(t => t.Frequency);
            if (totalWeight <= 0)
            {
                throw new Exception("No valid weight");
            }
            int roll = random.Next(totalWeight);
            int cumulative = 0;
            Tile chosen = possible[0];

            foreach (Tile t in possible)
            {
                //if (tile mostly black) 
                //        {
                //    Frequency = 1;
                //}     
                //else
                //{
                //    Frequency = 10;
                //}
                cumulative += t.Frequency;
                if (roll < cumulative)
                {
                    chosen = t;
                    break;
                }
            }

            history.Push(new SolverState(CloneGrid(), x, y, chosen.Id));

            cell.PossibleTiles = new List<int> { chosen.Id };

            queue.Enqueue((x, y));
            return chosen.Id;
        }

        private double CalculateEntropy(WaveCell cell)
        {
            double total = cell.PossibleTiles.Select(id => tileDict[id].Frequency).Sum();

            double entropy = 0;

            foreach (int id in cell.PossibleTiles)
            {
                double p = tileDict[id].Frequency / total;

                entropy -= p * Math.Log(p);
            }

            return entropy;
        }
        //Удаляем неподходящих соседей
        private void Propagate()
        {
            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                WaveCell cell = field.Grid[x, y];

                if (cell.IsEmpty)
                {
                    throw new Exception("Contradiction");
                }    

                foreach (var dir in directions)
                {
                    int nx = x + dir.dx;
                    int ny = y + dir.dy;

                    if (!InBounds(nx, ny))
                        continue;

                    WaveCell neighbor = field.Grid[nx, ny];

                    HashSet<int> allowed = GetAllowed(cell, dir.type);

                    bool changed = Restrict(neighbor, allowed);

                    if (changed)
                    {
                        queue.Enqueue((nx, ny));
                    }
                }
            }
        }
        
        //Правила
        private HashSet<int> GetAllowed(WaveCell cell, DirectionType dir)
        {
            HashSet<int> allowed = new HashSet<int>();

            foreach (int id in cell.PossibleTiles)
            {
                Tile tile = tileDict[id];

                switch (dir)
                {
                    case DirectionType.Right:
                        allowed.UnionWith(tile.AllowedRight);
                        break;
                    case DirectionType.Left:
                        allowed.UnionWith(tile.AllowedLeft);
                        break;
                    case DirectionType.Up:
                        allowed.UnionWith(tile.AllowedTop);
                        break;
                    case DirectionType.Down:
                        allowed.UnionWith(tile.AllowedBottom);
                        break;
                }
            }

            return allowed;
        }
        private bool Restrict(WaveCell cell, HashSet<int> allowed)
        {
            //// collapsed клетки не трогаем
            if (cell.IsCollapsed)
            {
                return false;
            }

            int before = cell.PossibleTiles.Count;
            //cell.PossibleTiles = cell.PossibleTiles.Where(id => allowed.Contains(id)).ToList();

            //if (cell.PossibleTiles.Count == 0)
            //{
            //    throw new Exception("Wave contradiction");
            //}

            //return before != cell.PossibleTiles.Count;

            List<int> filtered = cell.PossibleTiles.Where(id => allowed.Contains(id)).ToList();

            if (filtered.Count == 0)
            {
                throw new Exception("Wave contradiction");
            }

            cell.PossibleTiles = filtered;

            return before != filtered.Count;
        }

        private bool IsFinished()
        {
            foreach (WaveCell cell in field.Grid)
            {
                if (!cell.IsCollapsed)
                { 
                    return false; 
                }    
            }

            return true;
        }
        private bool InBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < field.Width && y < field.Height;
        }

        public Bitmap BuildBitmap(int tileSize)
        {
            Bitmap result = new Bitmap(field.Width * tileSize, field.Height * tileSize);

            using (Graphics g = Graphics.FromImage(result))
            {
                for (int y = 0; y < field.Height; y++)
                {
                    for (int x = 0; x < field.Width; x++)
                    {
                        WaveCell cell = field.Grid[x, y];

                        if (!cell.IsCollapsed)
                        {
                            continue;
                        }

                        int tileId = cell.PossibleTiles[0];
                        Tile tile = tileDict[tileId];

                        g.DrawImage(tile.Image, x * tileSize, y * tileSize);
                    }
                }
            }
            return result;
        }
        
        //штуки для отката
        private WaveCell[,] CloneGrid()
        {
            WaveCell[,] clone = new WaveCell[field.Width, field.Height];

            for (int y = 0; y < field.Height; y++)
            {
                for (int x = 0; x < field.Width; x++)
                {
                    clone[x, y] = new WaveCell(field.Grid[x, y].PossibleTiles);

                    clone[x, y].PossibleTiles = new List<int>(field.Grid[x, y].PossibleTiles);
                }
            }
            return clone;
        }

        private void RestoreGrid(WaveCell[,] snapshot)
        {
            for (int y = 0; y < field.Height; y++)
            {
                for (int x = 0; x < field.Width; x++)
                {
                    field.Grid[x, y].PossibleTiles = new List<int>(snapshot[x, y].PossibleTiles);
                }
            }
        }

        private bool Backtrack()
        {
            while (history.Count > 0)
            {
                SolverState state = history.Pop();
                RestoreGrid(state.GridCopy);

                WaveCell cell = field.Grid[state.X, state.Y];
                cell.PossibleTiles.Remove(state.ChosenTileId);

                if (cell.PossibleTiles.Count == 0)
                {
                    continue;
                } 

                queue.Clear();
                queue.Enqueue((state.X, state.Y));

                try
                {
                    Propagate();
                    return true;
                }
                catch
                {
                    continue;
                }
            }
            return false;
        }
        private void NotifyStateChanged()
        {
            StateChanged?.Invoke(field);
        }
        public Bitmap BuildPreviewBitmap(int tileSize)
        {
            Bitmap bmp = new Bitmap(field.Width * tileSize, field.Height * tileSize);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                for (int y = 0; y < field.Height; y++)
                {
                    for (int x = 0; x < field.Width; x++)
                    {
                        WaveCell cell = field.Grid[x, y];

                        Rectangle rect = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);

                        if (cell.IsCollapsed)
                        {
                            Tile tile = tileDict[cell.PossibleTiles[0]];
                            g.DrawImage(tile.Image, rect);
                        }
                        else
                        {
                            int entropy = cell.PossibleTiles.Count;
                            int gray = Math.Min(255, entropy * 20);

                            using (Brush b = new SolidBrush(Color.FromArgb(gray, gray, gray)))
                            {
                                g.FillRectangle(b, rect);
                            }

                            g.DrawRectangle(Pens.Black, rect);

                            g.DrawString(entropy.ToString(), SystemFonts.DefaultFont, Brushes.Red, rect.Location);
                        }
                    }
                }
            }
            return bmp;
        }

    }
}
