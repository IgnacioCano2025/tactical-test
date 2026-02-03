using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Grid/Shapes/Movement Crux", fileName = "Movement Crux", order = 0)]
    public class Crux : GridShapeSetting, IGridShape
    {
        public new IEnumerable<Vector2Int> Get(Vector2Int center)
        {
            return GetShape(center);
        }
    }
}