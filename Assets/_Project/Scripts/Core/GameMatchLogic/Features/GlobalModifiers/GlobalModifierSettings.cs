using System.Collections.Generic;
using UnityEngine;
using TS._Project.Scripts.Core.Factory;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Features/GlobalModifierSettings", fileName = "GlobalModifierSettings")]
    public class GlobalModifierSettings : ScriptableObject
    {
        [SerializeField] private GlobalModifierView view;
        [SerializeField] private GlobalModifierCardData[] globalModifiers;
        [SerializeField] private int pauseSeconds = 20;
        [SerializeField] private int choicesAmount = 3;
        [SerializeField] private List<int> turnsToShow = new() { 1 };

        public List<int> TurnsToShow => turnsToShow;
        public int ChoicesAmount => choicesAmount;
        public int PauseSeconds => pauseSeconds;
        public GlobalModifierView View => view;
        public GlobalModifierCardData[] Options => globalModifiers;

        public void Initialize()
        {
            
        }
    }
}
