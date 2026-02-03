using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack
{
    [System.Serializable]
    public class LongPassActionState: TurnState
    {
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private IGridMaskOutline _gridMaskOutline;

        //private bool _isTryingToCross;
        
        public LongPassActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _selectableTiles = new List<TileBehaviour>();
            //_isTryingToCross = DefineIfAddingSpecialActions(player.GetSelectedAthlete());
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();

            var rangeTiles = player.GetTilesWithingRange(player.GetSelectedAthlete().CurrentTile.Coords, 6);
            _gridMaskOutline.Show(rangeTiles);

            _selectableTiles = rangeTiles.Where(t => t.IsOccupied && t.Athlete.Owner == player && t.Athlete != player.GetSelectedAthlete()).ToList();
            
            rangeTiles.RemoveAll(t  => _selectableTiles.Contains(t));
            
            _overlayGrid.ShowTiles(rangeTiles, TileStatus.NonSelectable);
            _overlayGrid.ShowTiles(_selectableTiles, TileStatus.Selectable);
            
            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                player.ClearAthleteAction(player.GetSelectedAthlete());
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }

            // Note: Tile Selected and Highlighted
            _selectedTile = selectedTile;
            _overlayGrid.HighlightTileAt(_selectedTile.Coords);

            /*
            if (_isTryingToCross)
            {
                // Note: Show the arrow pointer
                var newCrossPass = new CrossPass(player, player.GetSelectedAthlete(),
                    _selectedTile.Athlete);
                _arrowPointerManager.ProcessAction(newCrossPass);
                uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
                return;
            }
            */
            
            // Note: Show the arrow pointer
            var newLongPass = new LongPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            _arrowPointerManager.ProcessAction(newLongPass);
            
            var energyCost = energyCostProvider.GetCostOf(newLongPass);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);
            
            
            uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
        }

        public override void Confirm()
        {
            /*
            if (_isTryingToCross)
            {
                var newCrossPass = new CrossPass(player, player.GetSelectedAthlete(),
                    _selectedTile.Athlete);
            
                player.AddTurnAction(newCrossPass);
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }
            */
            
            var newLongPass = new LongPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            player.AddTurnAction(newLongPass);
            statesController.SetState(statesController.BeginTurnState);
        }

        /*
        private bool DefineIfAddingSpecialActions(AthleteBehaviour selectedAthlete)
        {
            bool anyAthleteOnArea = player.GetAthletesOnThePitch().Any(athlete =>
                Vector2.Distance(athlete.CurrentTile.Coords, player.GetOpponentGoal().Goalkeeper.CurrentTile.Coords) <= 3);

            bool isEnableToCross = player.IsEnableToCross(selectedAthlete); //TODO: Change to a proper name is on area or something.

            if (isEnableToCross && anyAthleteOnArea)
                return true;

            return false;
        }
*/
        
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

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            
            _overlayGrid.HideAll();
            _gridMaskOutline.Hide();

            player.ClearTileSelectedCallbacks();
        }
    }
}