using System;
using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Defense
{
    [System.Serializable]
    public class MarkActionState: TurnState
    {
        private AthleteBehaviour _currentSelectedAthlete;
        private AthleteBehaviour _athleteToMark;
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private List<TileBehaviour> _selectableTiles;
        
        public MarkActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            _currentSelectedAthlete = player.GetSelectedAthlete();
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _selectableTiles = new List<TileBehaviour>();
            _athleteToMark = null;
            
            var opponentAthletes = player.GetOpponentAthletes()
                .Where(athlete => athlete.Data.Role != AthleteRole.Goalkeeper).ToList();
            
            foreach (var athlete in opponentAthletes)
                _selectableTiles.Add(athlete.CurrentTile);
            
            _overlayGrid.ShowTiles(_selectableTiles);
            
            // TODO: Show Opponent athlete tiles.
            // Make them selectable. 
            // After the tile selection proces show confirm action menu.

            player.OnTileSelected += TileSelected;
            
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }

            _athleteToMark = selectedTile.Athlete;
            
            _overlayGrid.HighlightTileAt(selectedTile.Coords);
            
            var newMarkTurnAction = new Mark(player, _currentSelectedAthlete, _athleteToMark);
            
            var energyCost = energyCostProvider.GetCostOf(newMarkTurnAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);
            
            _arrowPointerManager.ProcessAction(newMarkTurnAction);
            
            uiController.ShowConfirmActionsMenu(selectedTile.WorldPosition);
        }

        public override void Confirm()
        {
            SetActions();
            
            statesController.SetState(statesController.BeginTurnState);
        }

        private void SetActions()
        {
            var newMarkTurnAction = new Mark(player, _currentSelectedAthlete, _athleteToMark);
            
            player.AddTurnAction(newMarkTurnAction);
        }
        
        public override void ExitState()
        {
            _overlayGrid.HideAll();
            
            uiController.HideConfirmActionsMenu();
            player.ClearTileSelectedCallbacks();
        }
        
        public override void GoBack()
        {
            statesController.SetState(statesController.ChoseActionState);
        }

    }
}