using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Grid/Shapes/Square", fileName = "Square", order = 0)]
    public class Square : GridShapeSetting, IGridShape
    {
        public new IEnumerable<Vector2Int> Get(Vector2Int center)
        {
            return GetShape(center);
        }
    }
}