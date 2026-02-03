using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Defense
{
    // TODO: Right now this two clases are deprecated and all get solved in the ChoseDefenseActionState due the multiple selections feature.
    
    [System.Serializable]
    public class MarkAthleteActionState : TurnState
    {
        public MarkAthleteActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            uiController.ShowConfirmActionsMenu(player.GetSelectedAthlete());
        }

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            player.ClearTileSelectedCallbacks();
        }

        public override void Confirm()
        {
            var nullAction = new NullAthleteAction();

            player.AddTurnAction(nullAction);     
            statesController.SetState(statesController.WaitingForEndOfTurnState);
        }

        public override void Cancel()
        {
            statesController.SetState(statesController.ChoseAthleteState);
        }
    }
    
    public class BringSecondMarkActionState : TurnState
    {
        public BringSecondMarkActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            uiController.ShowConfirmActionsMenu(player.GetSelectedAthlete());
        }

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
        }

        public override void Confirm()
        {
            var nullAction = new NullAthleteAction();

            player.AddTurnAction(nullAction);     
            statesController.SetState(statesController.WaitingForEndOfTurnState);
        }

        public override void Cancel()
        {
            player.ClearTurnActions();
            statesController.SetState(statesController.ChoseAthleteState);
        }
    }
}