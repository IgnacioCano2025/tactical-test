using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Athlete Movement Area", fileName = "AthleteMovementArea", order = 0)]
    public class AthleteMovementAreaSettings : SerializedScriptableObject
    {
        [SerializeField] private GameMatchSettings matchSettings;
        
        public AthleteRole athleteRole;
        
        [TableMatrix(HorizontalTitle = "Movement Area", DrawElementMethod = "DrawColoredEnumElement", ResizableColumns = false, RowHeight = 16)]
        public bool[,] validMovementArea;
        
        [TableMatrix(HorizontalTitle = "Pressure Area", DrawElementMethod = "DrawColoredEnumElementPressure", ResizableColumns = false, RowHeight = 16)]
        public bool[,] pressureMovementArea;
        
        [TableMatrix(HorizontalTitle = "Positioning Area", DrawElementMethod = "DrawColoredEnumElementPositioning", ResizableColumns = false, RowHeight = 16)]
        public bool[,] positioningMovementArea;
        
        [TableMatrix(HorizontalTitle = "Influence Area", DrawElementMethod = "DrawColoredEnumElementInfluence", ResizableColumns = false, RowHeight = 16)]
        public bool[,] influenceMovementArea;
                
        [TableMatrix(HorizontalTitle = "Shooting Area", DrawElementMethod = "DrawColoredEnumElementShooting", ResizableColumns = false, RowHeight = 16)]
        public bool[,] shootingMovementArea;
        
                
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
        
        private static bool DrawColoredEnumElementPressure(Rect rect, bool value)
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

        private static bool DrawColoredEnumElementPositioning(Rect rect, bool value)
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
        
        private static bool DrawColoredEnumElementInfluence(Rect rect, bool value)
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
        
        private static bool DrawColoredEnumElementShooting(Rect rect, bool value)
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
        
        [Button("Initialize Area")]
        private void InitializeArea()
        {
            this.validMovementArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }

        [Button("Initialize Pressure Area")]
        private void InitializePressureArea()
        {
            this.pressureMovementArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
        
        [Button("Initialize Positioning Area")]
        private void InitializePositioningArea()
        {
            this.positioningMovementArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
        
        [Button("Initialize Influence Area")]
        private void InitializeInfluenceArea()
        {
            this.influenceMovementArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
        
        [Button("Initialize Shooting Area")]
        private void InitializeShootingArea()
        {
            this.shootingMovementArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
#endif
    }
    
}