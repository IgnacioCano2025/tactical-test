using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public class GridTile
    {
        public Vector2Int Coords { get; set; }
        public AthleteData Athlete { get; set; }
        public bool IsOccupied { get; set; }
        
        public GridTile(Vector2Int coords)
        {
            Coords = coords;
        }
    }
}