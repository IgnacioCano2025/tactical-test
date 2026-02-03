using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Match/Match State Settings", fileName = "Match State Settings", order = 0)]
    public class MatchStateSettings : ScriptableObject
    {
        //TODO: Could be its own scriptable object
        [Header("Time Settings")]
        public float HalfTimeDurationInMinutes;
        public int PlayerTurnDurationInSeconds;
        public int FirstInstanceDurationInSeconds;

        [Header("Action Resolution Settings")] 
        public ActionsResolutionSettings ResolutionSettings;
    }
}