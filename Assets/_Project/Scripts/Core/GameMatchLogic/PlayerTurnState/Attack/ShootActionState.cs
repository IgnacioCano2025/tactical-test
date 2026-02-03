using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack
{
    [System.Serializable]
    public class ShootActionState : TurnState
    {
        private IArrowPointerManager _arrowPointerManager;
        
        public ShootActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            
            // TODO: Here a UI should show the athlete that is going to perform the actual shoot.
            // And any other Interface Guidance for the user.
            uiController.ShowConfirmActionsMenu(player.GetSelectedAthlete());

            var opponentGoal = player.GetOpponentGoal();
            
            // Note: Show the arrow pointer
            var newShootAction = new Shoot(player, player.GetSelectedAthlete());
            _arrowPointerManager.ProcessAction(newShootAction);
            
            var energyCost = energyCostProvider.GetCostOf(newShootAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour tile)
        {
            player.OnTileSelected -= TileSelected;
            player.ClearAthleteAction(player.GetSelectedAthlete());
            statesController.SetState(statesController.ChoseAthleteState);
        }

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            player.ClearTileSelectedCallbacks();
        }

        public override void Confirm()
        {
            var newShootAction = new Shoot(player, player.GetSelectedAthlete());
            
            player.AddTurnAction(newShootAction);
           
            statesController.SetState(statesController.BeginTurnState);
        }

        public override void Cancel()
        {
            player.ClearAthleteAction(player.GetSelectedAthlete());
            statesController.SetState(statesController.BeginTurnState);
        }

        public override void GoBack()
        {
            player.ClearAthleteAction(player.GetSelectedAthlete());
            statesController.SetState(statesController.ChoseActionState);
        }
    }
}