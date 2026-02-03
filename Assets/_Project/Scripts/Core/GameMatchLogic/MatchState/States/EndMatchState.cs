using System.Collections;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class EndMatchState: MatchState
    {
        private GameMatchController _gameMatchController;
        private LocalPlayer _player;
        private LocalPlayer _opponent;
        
        public EndMatchState(MatchStateController stateController, GameMatchController matchController, LocalPlayer player, LocalPlayer opponent) : base(stateController)
        {
            _gameMatchController = matchController;
            _player = player;
            _opponent = opponent;
        }

        public override IEnumerator ExecuteState()
        {
            // TODO: Players go out of the pitch or any other animation goes here.
            // Fade out with the name of the player that wins
            // You Win or You lose.
            // Go to main menu the game. 

            _gameMatchController.GameEnded();
            yield break;
        }
    }
}