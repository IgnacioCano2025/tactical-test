using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    public interface IGridShape
    {
        IEnumerable<Vector2Int> Get(Vector2Int center);
    }
}