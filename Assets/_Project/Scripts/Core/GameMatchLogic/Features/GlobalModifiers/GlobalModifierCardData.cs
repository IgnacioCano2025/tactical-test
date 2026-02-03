using System;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    [Serializable, CreateAssetMenu(menuName = "Tactical Strikers/Features/ModifierCard", fileName = "ModifierCard")]
    public class GlobalModifierCardData : ScriptableObject
    {
        public string cardName => name;
        [TextArea(2, 5)]
        public string details;
        public Sprite image;
        public Sprite backgroundImage;
        public bool[] halfTimeToSpawn = new bool[2];
        public GOType type;
    }

    public enum GOType
    {
        DoubleGoal,
        GoalBuff,
        MidfielderBuff,
        PassBuff,
        WingBuff
    }
}
