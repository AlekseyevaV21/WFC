using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    public class WaveCell
    {
        //Проверяю всякую определенность тайлов (кто может быть соседями)
        public List<int> PossibleTiles { get; set; }

        public bool IsCollapsed => PossibleTiles.Count == 1;

        public bool IsEmpty => PossibleTiles.Count == 0;

        public WaveCell(List<int> allTileIds)
        {
            PossibleTiles = new List<int>(allTileIds);
        }

    }
}
