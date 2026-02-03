using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Special
{
    [System.Serializable]
    public class KickoffWithPossessionState : TurnState
    {
        private IOverlayGrid _overlayGrid;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;

        private bool anyActionSelected;
        
        public KickoffWithPossessionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            
        }
        public override void EnterState()
        {
            anyActionSelected = false;
            /*
            player.SetSelectedAthlete(player.GetAthleteWithTheBall());

            uiController.BuildMenu().WithShortPass().OnActionSelected += LowPassActionSelected;
            uiController.ShowMenu();
        */
        }

        private void LowPassActionSelected()
        {
            anyActionSelected = true;
            
            statesController.SetState(statesController.InitialPassActionState);
        }

        public override void ExitState()
        {
/*            uiController.HideMenu();

            if (!anyActionSelected)
                DoPassToDefaultAthlete();
  */          
            player.ClearTileSelectedCallbacks();
        }
        
        private void DoPassToDefaultAthlete()
        {
            var selectedAthlete = player.GetSelectedAthlete();

            var newLowPassAction = new InitialPass(player, player.GetSelectedAthlete(), player.GetAthletesOnThePitch()
                    .FirstOrDefault(athlete => athlete.Data.Role != AthleteRole.Goalkeeper 
                                               && selectedAthlete.Data.Id != athlete.Data.Id));
            
            player.AddTurnAction(newLowPassAction);
        }
    }
    
}