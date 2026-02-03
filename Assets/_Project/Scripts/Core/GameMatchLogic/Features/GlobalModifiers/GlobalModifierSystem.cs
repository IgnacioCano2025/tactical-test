using System;
using UnityEngine;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    [Serializable]
    public class GlobalModifierSystem : PlayerTurnFeature
    {
        [SerializeField] private GlobalModifierSettings globalModifierSettings;
        private GlobalModifierView _view;

        protected override void InjectDependencies()
        {
            _view = Instantiate(globalModifierSettings.View);
            _view.Initialize();
        }

        protected override void EachTimePlayerTurnBegin(int number)
        {
            _turnCount++;

            if (IsTimeToShow)
            {
                for (int i = 0; i < globalModifierSettings.ChoicesAmount; i++)
                {
                    var rand = UnityEngine.Random.Range(0, globalModifierSettings.Options.Length);

                    var selectedCard = globalModifierSettings.Options[rand];

                    _view.CreateGlobalModifierCard(selectedCard, OnSelectCard);
                }

                _view.Show();
                _view.StarTimer(globalModifierSettings.PauseSeconds, ResumeGame);
            }
        }

        //la machancha de las machanchas, no me importa nada!
        private void OnSelectCard(GlobalModifierCardData cardData)
        {
            _view.selectedCard = true;

            switch (cardData.type)
            {
                case GOType.DoubleGoal:
                    _gameMatchController.goalMultiplier = 2;
                    break;
                case GOType.GoalBuff:
                    foreach (var athlete in _gameMatchController.GetLocalPlayerAthletes())
                    {
                        athlete.ApplySpecialEffects(1.15f);
                    }
                    break;
                case GOType.MidfielderBuff:
                    foreach (var athlete in _gameMatchController.GetLocalPlayerAthletes())
                    {
                        if (IsMidfielder(athlete.Data.Role))
                        {
                            athlete.ApplySpecialEffects(1.2f);
                        }
                    }
                    break;
                case GOType.PassBuff:
                    foreach (var athlete in _gameMatchController.GetLocalPlayerAthletes())
                    {
                        athlete.ApplyPassBuff(50f);
                    }
                    break;
                case GOType.WingBuff:
                    foreach (var athlete in _gameMatchController.GetLocalPlayerAthletes())
                    {
                        if (IsDefender(athlete.Data.Role))
                        {
                            athlete.ApplyDefenseBuff(50f);
                        }
                    }
                    break;
                default:
                    break;
            }

            Debug.Log($"Player has selected {cardData.cardName}");
            _view.Hide();
        }

        private void ResumeGame()
        {
            OnSelectCard(globalModifierSettings.Options[UnityEngine.Random.Range(0, globalModifierSettings.Options.Length)]);
            _view.Hide();
        }

        protected override void EveryTimeHalftimeEnds()
        {
            _turnCount = 0;
            _gameMatchController.goalMultiplier = 1;

            foreach (var athlete in _gameMatchController.GetLocalPlayerAthletes())
            {
                if (IsMidfielder(athlete.Data.Role))
                {
                    athlete.ApplySpecialEffects(1.2f);
                }

                if (IsDefender(athlete.Data.Role))
                {
                    athlete.UnapplyDefenseBuff(50f);
                }

                athlete.UnapplyPassBuff(50f);
                athlete.UnapplySpecialEffects(1.5f);
            }
        }

        private bool IsTimeToShow => globalModifierSettings.TurnsToShow.Contains(_turnCount);
        private bool IsMidfielder(AthleteRole Role) => Role is AthleteRole.CenterMidfielder ||
                             Role is AthleteRole.LeftMidfielder ||
                            Role is AthleteRole.RightMidfielder;
        private bool IsDefender(AthleteRole Role) => Role is AthleteRole.Defender;
    }
}
