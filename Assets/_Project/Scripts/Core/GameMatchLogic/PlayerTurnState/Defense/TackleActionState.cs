using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Defense
{
    [System.Serializable]
    public class TackleActionState: TurnState
    {
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private IGridMaskOutline _gridMaskOutline;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private AthleteBehaviour _currentSelectedAthlete;
        
        public TackleActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {

        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();
            
            _selectableTiles = new List<TileBehaviour>();
            _selectedTile = null;

            _currentSelectedAthlete = player.GetSelectedAthlete();

            //TODO: Find another way to do this! Allocating memory seams unnecessary
            var possibleTiles = player.GetTilesAroundInShape(_currentSelectedAthlete.CurrentTile, 1, ScriptableObject.CreateInstance<Circle>());
            
            //_selectableTiles = _currentSelectedAthlete.CurrentTile.Neighbours.Where(t => t.IsOccupied && t.Athlete.Owner != player).ToList();
            _selectableTiles = _currentSelectedAthlete.CurrentTile.Neighbours.Where(t => t.IsOccupied 
                && t.Athlete.Owner != player && t.Athlete.HasTheBall 
                && t.Athlete.Data.Role != AthleteRole.Goalkeeper).ToList();

            _gridMaskOutline.Show(possibleTiles);
            _overlayGrid.ShowTiles(_selectableTiles, TileStatus.Selectable);

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }

            _selectedTile = selectedTile;
            
            _overlayGrid.HighlightTileAt(_selectedTile.Coords);
            uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
            
            var newTackleAction = new Tackle(player, player.GetSelectedAthlete(),
                _selectedTile);
            
            var energyCost = energyCostProvider.GetCostOf(newTackleAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);
            
            _arrowPointerManager.ProcessAction(newTackleAction);
        }
        
        public override void Confirm()
        {
            SetActions();
            
            statesController.SetState(statesController.BeginTurnState);
        }

        public override void Cancel()
        {
            statesController.SetState(statesController.BeginTurnState);
        }
        
        private void ShowAvailableTilesToTackle()
        {
            _selectableTiles = player.GetTilesAroundSelectedAthlete(1);
            var tilesWithMyAthletes = _selectableTiles.FindAll(tile => tile.Athlete != null && tile.Athlete.Owner == player);

            foreach (var tile in tilesWithMyAthletes)
                _selectableTiles.Remove(tile);
            
            _overlayGrid.ShowTiles(_selectableTiles);

            player.OnTileSelected += TileSelected;
        }

        private void SetActions()
        {
            var newTackleAction = new Tackle(player, player.GetSelectedAthlete(),
                _selectedTile);
            
            player.AddTurnAction(newTackleAction);
        }
        
        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            _overlayGrid.HideAll();
            _gridMaskOutline.Hide();
            player.ClearTileSelectedCallbacks();
        }
        
        public override void GoBack()
        {
            statesController.SetState(statesController.ChoseActionState);
        }
    }
}