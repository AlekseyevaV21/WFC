using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    internal class SolverState
    {
        public WaveCell[,] GridCopy {get; set;}

        public int X {get; set;}
        public int Y {get; set;}

        public int ChosenTileId {get; set;}

        public SolverState(WaveCell[,] gridCopy, int x, int y, int chosenTileId)
        {
            GridCopy = gridCopy;
            X = x;
            Y = y;
            ChosenTileId = chosenTileId;
        }
    }
}
