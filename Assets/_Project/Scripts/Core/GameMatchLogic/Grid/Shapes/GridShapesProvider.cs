using System;
using System.Collections.Generic;
using TS._Project.Scripts.Core.Installers;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    public class GridShapesProvider: MonoBehaviour, IServiceInstaller, IGridShapeProvider
    {
        [Header("Shapes")]
        
        [Header("Squares")]
        [SerializeField] private Square squareRangeOne;
        [SerializeField] private Square squareRangeTwo;
        [SerializeField] private Square squareRangeThree;
        
        [Header("Circles")]
        [SerializeField] private Circle circlesRangeOne;
        [SerializeField] private Circle circlesRangeTwo;
        [SerializeField] private Circle circlesRangeThree;

        [Header("Crux")]
        [SerializeField] private Crux cruxRangeOne;
        [SerializeField] private Crux cruxRangeTwo;
        [SerializeField] private Crux cruxRangeThree;
        
        public void Install()
        {
            ServiceLocator.Instance.RegisterService<IGridShapeProvider>(this);
        }

        public IEnumerable<Vector2Int> GetCircle(Vector2Int center, int range)
        {
            switch (range)
            {
                case 1:
                    return circlesRangeOne.Get(center);
                case 2:
                    return circlesRangeTwo.Get(center);
                case 3:
                    return circlesRangeThree.Get(center);
                default:
                    Debug.LogWarning("There is not a Shape registered with that range size.");
                    return squareRangeOne.Get(center);
            }
        }

        public IEnumerable<Vector2Int> GetSquare(Vector2Int center, int range)
        {
            switch (range)
            {
                case 1:
                    return squareRangeOne.Get(center);
                case 2:
                    return squareRangeTwo.Get(center);
                case 3:
                    return squareRangeThree.Get(center);
                default:
                    Debug.LogWarning("There is not a Shape registered with that range size.");
                    return squareRangeOne.Get(center);
            }
        }

        public IEnumerable<Vector2Int> GetCrux(Vector2Int center, int range)
        {
            switch (range)
            {
                case 1:
                    return cruxRangeOne.Get(center);
                case 2:
                    return cruxRangeTwo.Get(center);
                case 3:
                    return cruxRangeThree.Get(center);
                default:
                    Debug.LogWarning("There is not a Shape registered with that range size.");
                    return squareRangeOne.Get(center);
            }
        }
    }

    public interface IGridShapeProvider
    {
        public IEnumerable<Vector2Int> GetCircle(Vector2Int center, int range);
        public IEnumerable<Vector2Int> GetSquare(Vector2Int center, int range);
        public IEnumerable<Vector2Int> GetCrux(Vector2Int center, int range);
    }
}