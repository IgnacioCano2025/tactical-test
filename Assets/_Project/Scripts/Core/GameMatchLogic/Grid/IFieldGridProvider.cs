using System.Collections.Generic;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public interface IFieldGridProvider
    {
        public Task<Vector2Int> GetFieldSize();
        public Task<bool> TrySetAthletesPositions(Dictionary<AthleteBehaviour, Vector2Int > squad);
    }
}