using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Grid/Shapes/Circle", fileName = "Circle", order = 0)]
    public class Circle : GridShapeSetting, IGridShape
    {
        public new IEnumerable<Vector2Int> Get(Vector2Int center)
        {
            return GetShape(center);
        }
    }
}