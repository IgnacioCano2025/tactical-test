using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Special
{
    [System.Serializable]
    public class CrossPassActionState: TurnState
    {
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        
        public CrossPassActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            
        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            
            _selectableTiles = new List<TileBehaviour>();
            
            var athletesOnThePitch = player.GetAthletesOnThePitch()
                .Where(athlete => athlete != player.GetSelectedAthlete() && Vector2.Distance(athlete.CurrentTile.Coords,
                    player.GetOpponentGoal().Goalkeeper.CurrentTile.Coords) <= 3f).ToList();
            
            foreach (var athleteBehaviour in athletesOnThePitch)
                _selectableTiles.Add(athleteBehaviour.CurrentTile);
            
            _overlayGrid.ShowTiles(_selectableTiles);
            
            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }

            // Note: Tile Selected and Highlighted
            _selectedTile = selectedTile;
            _overlayGrid.HighlightTileAt(_selectedTile.Coords);
            
            // Note: Show the arrow pointer
            var newCrossPass = new CrossPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            _arrowPointerManager.ProcessAction(newCrossPass);
            
            //TODO: Add a new arrow pointing twards the goal
            
            uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
        }

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            
            _overlayGrid.HideAll();
            player.ClearTileSelectedCallbacks();
        }

        public override void Confirm()
        {
            var newCrossPass = new CrossPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            player.AddTurnAction(newCrossPass);
            statesController.SetState(statesController.ChoseAthleteState);
        }

        public override void Cancel()
        {
            statesController.SetState(statesController.ChoseAthleteState);
        }
    }
}