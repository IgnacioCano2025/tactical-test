using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections.Generic;
using TS._Project.Scripts.Core.Factory;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PowerUps
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Features/PowerUpSettings", fileName = "PowerUpSettings")]
    public class PowerUpSettings : SerializedScriptableObject, OptionFactoryConfigurator<PowerUp>
    {
        [SerializeField] private GameMatchSettings matchSettings;
        [SerializeField] private PowerUp[] powerUps;
        [Tooltip("Initial Count of Power Ups")]
        [SerializeField] private int poolObjectInitialCount;
        [SerializeField] private List<int> turnsToSpawn = new() { 1, 5};
        [SerializeField] private int maxAmount = 1;
        [SerializeField] private int minAmount = 3;

        [SerializeField, TableMatrix(HorizontalTitle = "Spawn Area", DrawElementMethod = "DrawColoredEnumElement", ResizableColumns = false, RowHeight = 16)]
        public bool[,] spawnArea;

        public PowerUp[] Options => powerUps;
        public int PoolObjectCount => poolObjectInitialCount;
        public List<int> TurnsToSpawn => turnsToSpawn;
        public int GetAmount => UnityEngine.Random.Range(minAmount, maxAmount);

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

        [Button("Initialize Spawn Area")]
        private void InitializeArea()
        {
            this.spawnArea = new bool[matchSettings.fieldDimensions.x, matchSettings.fieldDimensions.y];
        }
#endif
    }


}