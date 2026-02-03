using System;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState
{
    public class BeginTurnState : TurnState
    {
        public BeginTurnState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            Debug.Log($"Player Turn State Begin: Role is {player.CurrentTeamRole}", player.gameObject);

            //Note: Add this to use automatic initial turn resolution.
            /*
            if (player.CurrentTeamRole == TeamRole.KickoffWithoutPossession)
            {
                statesController.SetState(statesController.KickoffWithoutPossessionState);
                return;
            }
            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession)
            {
                statesController.SetState(statesController.KickoffWithPossessionState);
                return;
            }
            */
            
            statesController.SetState(statesController.ChoseAthleteState);
        }

        public override void ExitState()
        {
            uiController.HideMenu();

            Debug.Log("Exit Begin Turn");
        }
    }
    
    [System.Serializable]
    public class WaitingForEndOfTurnState : TurnState
    {
        public WaitingForEndOfTurnState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            Debug.Log("Just Waiting");
        }

        public override void ExitState()
        {
            Debug.Log("Exit Waiting");
        }
    }
}