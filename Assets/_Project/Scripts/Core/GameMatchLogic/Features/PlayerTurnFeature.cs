using System;
using UnityEngine;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    [Serializable]
    public abstract class PlayerTurnFeature : MonoBehaviour
    {
        protected GameMatchController _gameMatchController;
        protected MatchStateController _matchStateController;
        protected FieldGridController _fieldGridController;
        protected int _turnCount = 0;

        public void Initialize(GameMatchController gameMatchController, MatchStateController matchStateController, FieldGridController fieldGridController)
        {
            _matchStateController = matchStateController;
            _fieldGridController = fieldGridController;
            _gameMatchController = gameMatchController;

            _matchStateController.OnPlayerTurnBegins += EachTimePlayerTurnBegin;
            _matchStateController.OnHalfTimeBreakEnded += EveryTimeHalftimeEnds;

            InjectDependencies();
        }

        public void Dispose()
        {
            _turnCount = 0;
           _matchStateController.OnPlayerTurnBegins -= EachTimePlayerTurnBegin;
           _matchStateController.OnHalfTimeBreakEnded -= EveryTimeHalftimeEnds;
        }

        protected abstract void InjectDependencies();
        protected abstract void EachTimePlayerTurnBegin(int number);
        protected abstract void EveryTimeHalftimeEnds();
    }
}
