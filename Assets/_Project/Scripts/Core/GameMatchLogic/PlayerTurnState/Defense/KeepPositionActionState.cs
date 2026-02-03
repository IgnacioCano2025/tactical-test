using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Defense
{
    [System.Serializable]
    public class KeepPositionActionState: TurnState
    {
        private AthleteBehaviour _currentSelectedAthlete;
        
        public KeepPositionActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            _currentSelectedAthlete = player.GetSelectedAthlete();
            uiController.ShowConfirmActionsMenu(_currentSelectedAthlete);
            
            var newKeepPositionAction = new KeepPosition(player, _currentSelectedAthlete);

            var energyCost = energyCostProvider.GetCostOf(newKeepPositionAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            player.OnTileSelected -= TileSelected;

            statesController.SetState(statesController.ChoseAthleteState);
        }

        public override void Confirm()
        {
            SetActions();
            
            statesController.SetState(statesController.ChoseAthleteState);
        }

        private void SetActions()
        {
            var newKeepPositionAction = new KeepPosition(player, _currentSelectedAthlete);
            
            player.AddTurnAction(newKeepPositionAction);
        }
        
        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            player.ClearTileSelectedCallbacks();
        }

        public override void Cancel()
        {
            statesController.SetState(statesController.ChoseActionState);
        }

        public override void GoBack()
        {
            statesController.SetState(statesController.ChoseActionState);
        }
    }
}