using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions.ActionButtons
{
    [CreateAssetMenu(menuName = "Tactical Strikers/UI/Action Button Settings", fileName = "ActionButtonSettings", order = 0)]
    public class UIAthleteActionButtonSettings : ScriptableObject
    {
        public Material activeTextMaterial;
        public Material inactiveTextMaterial;
    }
}