using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid
{
    [System.Serializable]
    public class GridVertexNode
    {
        public Vector2Int Coords;
        public int Appearances;
        public bool Visited;

        public GridVertexNode(Vector2Int coords, int appearances)
        {
            Coords = coords;
            Appearances = appearances;
        }
    }

    public interface IGridMaskOutline
    {
        public void Show(List<TileBehaviour> tiles);
        public void Hide();
    }
    
    public class GridMaskOutline : MonoBehaviour, IGridMaskOutline, ILateGameObjectInitializer
    {
        [Header("Dependencies")] 
        [SerializeField] private LineRenderer line;
        
        [Header("Settings")] 
        [SerializeField] private float lineWidth; 
        [SerializeField] private Material materialForTheLine;
        [SerializeField] private Vector3 offset;
        [SerializeField] private float outlineDisplacementSpeed;
        
        public List<TileBehaviour> testTiles; //Note: We can perfectly use a list of Vector2
       
        private List<GridVertexNode> _nodes;

        private Material lineMaterial;
        private int hash_OutlineDisplacement = Shader.PropertyToID("_Displacement");
        
        
        [Button("Test Show Outline")]
        private void TestShowTilesOutline()
        {
            LateInitialize();
            FromTilesToGridVertexes(testTiles);
            Drawline(GetLinePath());
        }

        public void LateInitialize()
        {
            line.material = materialForTheLine;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.loop = true;
            
            ServiceLocator.Instance.RegisterService<IGridMaskOutline>(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IGridMaskOutline>();
        }

        public void Show(List<TileBehaviour> tiles)
        {
            FromTilesToGridVertexes(tiles);
            Drawline(GetLinePath());
            StartCoroutine(UpdateLine());
        }

        public void Hide()
        {
            StopAllCoroutines();
            line.positionCount = 0;
        }
        
        private void FromTilesToGridVertexes(List<TileBehaviour> tilesToOutline)
        {
            _nodes = new List<GridVertexNode>();

            var tiles = tilesToOutline.OrderBy(t => Vector2.Distance(t.Coords, Vector2.left * 100)).ToList();
            
            foreach (var tile in tiles)
            {
                var corners = new List<GridVertexNode>();
                // Note: upperLeftNode
                corners.Add(new GridVertexNode(new Vector2Int(tile.Coords.x, tile.Coords.y), 1));
                // Note: upperRightNode
                corners.Add(new GridVertexNode(new Vector2Int(tile.Coords.x, tile.Coords.y) + new Vector2Int(0,1), 1));
                // Note: lowerLeftNode
                corners.Add(new GridVertexNode(new Vector2Int(tile.Coords.x, tile.Coords.y) +  new Vector2Int(1,0), 1));
                // Note: lowerRightNode
                corners.Add(new GridVertexNode(new Vector2Int(tile.Coords.x, tile.Coords.y) + new Vector2Int(0,1) + new Vector2Int(1,0), 1));

                foreach (var corner in corners)
                {
                    var anyCornerAlreadyThere= _nodes.Any(t => corner.Coords == t.Coords);

                    if (anyCornerAlreadyThere)
                    {
                        var node = _nodes.FirstOrDefault(t => corner.Coords == t.Coords);
                        node.Appearances++;
                    }
                    else
                    {
                        if (!_nodes.Contains(corner))
                        {
                            _nodes.Add(corner);
                        }
                    }
                }
            }
        }
        
        private Vector3[] GetLinePath()
        {
            var linePositions = new List<Vector3>();
            var nodesToTravel = _nodes.Where(t => t.Appearances <= 3).ToList();

            VisitNode(nodesToTravel[0], nodesToTravel, ref linePositions);

            line.positionCount = linePositions.Count;
            return linePositions.ToArray();
        }

        private void Drawline(Vector3[] linePositions)
        {
            for (int i = 0; i < linePositions.Length; i++)
            {
                    line.SetPosition(i, linePositions[i] + offset);
            }
        }
        
        private void VisitNode(GridVertexNode currentNodeToCheck, List<GridVertexNode> nodesToTravel, ref List<Vector3> linePositions)
        {
            Vector2Int currentNodeCoords = currentNodeToCheck.Coords;
            
            if (nodesToTravel.Count == 1)
            {
                linePositions.Add(new Vector3(currentNodeToCheck.Coords.x, 0, currentNodeToCheck.Coords.y));
                return;
            }

            var nearNodes = nodesToTravel.Where(t => t.Coords == currentNodeToCheck.Coords + new Vector2Int(-1, 0) ||
                                                     t.Coords == currentNodeToCheck.Coords + new Vector2Int(0, 1) || 
                                                     t.Coords == currentNodeToCheck.Coords + new Vector2Int(1, 0) ||
                                                     t.Coords == currentNodeToCheck.Coords + new Vector2Int(0, -1))
                .OrderBy(t => t.Appearances).ToList();

            
            if (!(currentNodeToCheck.Appearances == 3 && nearNodes[0].Appearances == 3))
            {
                currentNodeToCheck.Visited = true;
                linePositions.Add(new Vector3(currentNodeToCheck.Coords.x, 0, currentNodeToCheck.Coords.y));
                nodesToTravel.Remove(currentNodeToCheck);

                if (nearNodes.Count > 0)
                {
                    VisitNode(nearNodes[0], nodesToTravel, ref linePositions);
                }
                return;
            }
        }
        
        private IEnumerator UpdateLine()
        {
            float displacementValue = 0;
            
            while (isActiveAndEnabled)
            {
                displacementValue += Time.deltaTime * outlineDisplacementSpeed;
                line.material.SetFloat(hash_OutlineDisplacement, displacementValue);
                yield return null;
            }
        }
    }
}
