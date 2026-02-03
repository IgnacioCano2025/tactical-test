using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes
{
    public class GridShapeSetting : SerializedScriptableObject, IGridShape
    {
        [SerializeField] protected GameMatchSettings matchSettings;
        
        [TableMatrix(HorizontalTitle = "Shape", DrawElementMethod = "DrawColoredEnumElement", ResizableColumns = false, RowHeight = 16)]
        public bool[,] shape;

        protected IEnumerable<Vector2Int> GetShape(Vector2Int center)
        {
            int centralRow = shape.GetLength(0) / 2;
            int centralColumn = shape.GetLength(1) / 2;
            
            for (int i = 0; i < shape.GetLength(0); i++)
            {
                for (int j = 0; j < shape.GetLength(1); j++)
                {
                    if (shape[i, j] != true) continue;
                    
                    int rowOffsetFromCenter = centralRow - i;
                    int columnOffsetFromCenter = centralColumn - j;
                    yield return new Vector2Int(center.x + rowOffsetFromCenter, center.y + columnOffsetFromCenter);
                }
            }
        }
        
#if UNITY_EDITOR // Editor-related code must be excluded from builds
        private static bool DrawColoredEnumElement(Rect rect, bool value)
        {
            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                value = !value;
                GUI.changed = true;
                Event.current.Use();
            }
    
            UnityEditor.EditorGUI.DrawRect(rect.Padding(1), value ? new Color(0.1f, 0.8f, 0.2f) : new Color(0, 0, 0, 0.5f));
    
            return value;
        }
        
#endif
        [Button("Initialize Shape")]
        private void InitializeShape()
        {
            this.shape = new bool[13, 13]; //TODO: Could be a setting. But for now is better to be decouple from the real grid size
        }

        public IEnumerable<Vector2Int> Get(Vector2Int center)
        {
            yield return new Vector2Int();
        }
    }
}