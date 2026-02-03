using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public class FieldGridLocal:  IFieldGridProvider
    {
        private GridTile[,] _fieldGrid;
        private Vector2Int _fieldGridSize;
        
        public FieldGridLocal(Vector2Int fieldGridSize)
        {
            _fieldGridSize = fieldGridSize;
            _fieldGrid = new GridTile[_fieldGridSize.x, _fieldGridSize.y];
            
            for (int i = 0; i < _fieldGridSize.x; i++)
            {
                for (int j = 0; j < _fieldGridSize.y; j++)
                {
                    _fieldGrid[i, j] = new GridTile(new Vector2Int(i,j));
                }
            }
        }

        public async Task<Vector2Int> GetFieldSize()
        {
            await Task.Delay(1500);
            return _fieldGridSize;
        }

        // TODO: When on server side, this will confirm valid positions and return an error if any.
        public async Task<bool> TrySetAthletesPositions(Dictionary<AthleteBehaviour, Vector2Int> squad)
        {
            await Task.Delay(1500);
            return true;
        }
    }
}