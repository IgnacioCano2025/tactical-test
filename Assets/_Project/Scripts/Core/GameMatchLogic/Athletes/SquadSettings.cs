using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TS._Project.Scripts.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    
    [CreateAssetMenu(menuName = "Tactical Strikers/Squad Settings/Create Squad Settings", fileName = "SquadSettings", order = 0)]
    public class SquadSettings: SerializedScriptableObject
    {
        [Header("Dependencies")] 
        [SerializeField] private GameMatchSettings matchSettings;
        
        public List<AthleteDataSo> squadAthletes;
        
        [TableMatrix(HorizontalTitle = "Custom Cell Drawing", DrawElementMethod = "DrawColoredEnumElement", ResizableColumns = false, RowHeight = 16)]
        public bool[,] SquadPositionIndexes;
        
        public int kickoffAthleteIndex;
        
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

        [Button("Init Squad Formation")]
        private void InitQuadFormation()
        {
            this.SquadPositionIndexes = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
#endif
    }
}