using System;
using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;
using TS._Project.Scripts.Core.Factory;

namespace TS._Project.Scripts.Core.GameMatchLogic.PowerUps
{
    [Serializable]
    public class PowerUpSystem : PlayerTurnFeature
    {
        [SerializeField] private PowerUpSettings _configurator;
        private OptionFactory<PowerUp, PID> _powerUpFactory;

        private List<PowerUp> _spawnedPowerUps;

        protected override void InjectDependencies()
        {
            _powerUpFactory = new(_configurator, true);
            _spawnedPowerUps = new();
        }

        //This implementation doesn't consider that power ups spawns on different turns or by probabilities or if its have different tile patterns or different amounts.
        protected override void EachTimePlayerTurnBegin(int number) //??
        {
            _spawnedPowerUps.ForEach(powerUp =>
            {
                  if (powerUp.ItsInUse)
                  {
                      powerUp.UpdatePerTurn();
                  }
                  else
                  {
                      powerUp.DoRecycle();
                  }
            });


            _spawnedPowerUps.RemoveAll(powerUp => !powerUp.ItsInUse);

            _turnCount++;

            if (IsTimeToSpawn)
            {
                var tiles = _fieldGridController.GetRandomNonAdyacentTiles(_configurator.GetAmount, _configurator.spawnArea);

                for (int i = 0; i < tiles.Count; i++)
                {
                    var instance = Show(tiles[i].transform);
                    _spawnedPowerUps.Add(instance);
                }
            }
        }

        protected override void EveryTimeHalftimeEnds()
        {
            _turnCount = 0;
        }

        private PowerUp Show(UnityEngine.Transform transform)
        {
            return _powerUpFactory.CreateById(_configurator.Options[0], transform);
        }

        private bool IsTimeToSpawn => _configurator.TurnsToSpawn.Contains(_turnCount);
    }
}
