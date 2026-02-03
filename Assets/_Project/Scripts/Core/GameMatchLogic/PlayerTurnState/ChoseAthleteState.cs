using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState
{
    public class ChoseAthleteState: TurnState
    {
        private List<TileBehaviour> _selectableTiles;
        
        public ChoseAthleteState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            _selectableTiles = new List<TileBehaviour>();
        }

        public override void EnterState()
        {
            _selectableTiles.Clear();
            player.SetSelectedAthlete(null);
            
            var availableAthletes = player.GetAthletesOnThePitch()
                .Where(athlete => athlete.Data.Role != AthleteRole.Goalkeeper)
                .ToList();

            if (player.CurrentTeamRole == TeamRole.GoalKick)
                availableAthletes.Add(player.GetGoalKeeper());

            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession)
                player.GetAthleteWithTheBall().MaterialController.Highlight(true);
            
            foreach (var athleteBehaviour in availableAthletes)
                _selectableTiles.Add(athleteBehaviour.CurrentTile);

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
                return;

            player.OnTileSelected -= TileSelected;
            player.SetSelectedAthlete(selectedTile.Athlete);
            
            statesController.SetState(statesController.ChoseActionState);
        }

        public override void ExitState()
        {
            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession)
                player.GetAthleteWithTheBall().MaterialController.Highlight(false);
            
            player.ClearTileSelectedCallbacks();
        }
    }
}