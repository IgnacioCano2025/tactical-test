using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Match/Match Data", fileName = "Match Data", order = 0)]
    public class GameMatchSettings: ScriptableObject
    {
        public bool showGrid;
        public bool PlayAgainstAI;
        public bool PlayerUsesAutomaticActions;
        public Vector2Int fieldDimensions;
        public bool automaticFirstTurn;
    }
}