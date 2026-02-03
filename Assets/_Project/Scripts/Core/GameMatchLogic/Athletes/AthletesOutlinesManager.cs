using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public class AthletesOutlinesManager: MonoBehaviour, ILateGameObjectInitializer
    {
        [Title("Dependencies")] [SerializeField]
        private MatchStateController matchStateController;
        [SerializeField] private LocalPlayer player;
        [SerializeField] private LocalPlayer opponent;
        [SerializeField] private BallBehaviour ball;

        [Title("Settings")] 
        [SerializeField][Range(0f, 10f)] private float outlineDefaultWidth;
        [SerializeField] [Range(0f, 10f)] private float outlineHighlightWidth;
        [SerializeField] private Color playerAthletesColor;
        [SerializeField] private Color opponentAthletesColor;
        [SerializeField] private Color athleteColor;
        [SerializeField] private Color ballColor;
        
        private List<AthleteBehaviour> _playerAthletes;
        private List<AthleteBehaviour> _opponentAthletes;
        
        
        public void LateInitialize()
        {
            matchStateController.OnPlayerTurnBegins += PlayerTurnBegins;
            matchStateController.OnHalfTimeBreakReached += ReachedHalftime;
            
            _playerAthletes = player.GetAthletesOnThePitch();
            _opponentAthletes = opponent.GetAthletesOnThePitch();

            foreach (var athlete in _playerAthletes)
            {
                athlete.MaterialController.SetDefaultColor(playerAthletesColor);
                athlete.MaterialController.SetDefaultWidth(outlineDefaultWidth);
                athlete.MaterialController.SetHighlightColor(athleteColor);
                athlete.MaterialController.SetHighlightWidth(outlineHighlightWidth);
                athlete.OnSelectionChange += PlayerAthleteSelectionChange;
                athlete.OnBallPossessed += BallPossessedByPlayer;
            }
            
            foreach (var athlete in _opponentAthletes)
            {
                athlete.MaterialController.SetDefaultColor(opponentAthletesColor);
                athlete.MaterialController.SetDefaultWidth(outlineDefaultWidth);
                athlete.MaterialController.SetHighlightColor(athleteColor);
                athlete.MaterialController.SetHighlightWidth(outlineHighlightWidth);
                athlete.OnBallPossessed += BallPossessedByOpponent;
                //athlete.OnSelectionChange += OpponentAthleteSelectionChange;
            }
            
            ball.GraphicsController.SetDefaultColor(ballColor);
            ball.GraphicsController.SetDefaultWidth(outlineDefaultWidth);
            ball.GraphicsController.SetHighlightColor(athleteColor);
            ball.GraphicsController.SetHighlightWidth(outlineHighlightWidth);
            ball.GraphicsController.SwitchOutline(false);
        }
        
        private void BallPossessedByPlayer(AthleteBehaviour obj)
        {
            ball.GraphicsController.SetDefaultColor(playerAthletesColor);
        }
        private void BallPossessedByOpponent(AthleteBehaviour obj)
        {
            ball.GraphicsController.SetDefaultColor(opponentAthletesColor);
        }

        private void PlayerTurnBegins(int turnValue)
        {
            SwitchPlayerAthletesOutlines(true);
            SwitchOpponentAthletesOutlines(true);
            ball.GraphicsController.SwitchOutline(true);
        }
        
        private void ReachedHalftime()
        {
            SwitchPlayerAthletesOutlines(false);
            SwitchOpponentAthletesOutlines(false);
            ball.GraphicsController.SwitchOutline(false);
        }

        public void SwitchPlayerAthletesOutlines(bool isOn)
        {
            foreach (var athlete in _playerAthletes)
                athlete.MaterialController.SwitchOutline(isOn);
        }
        
        public void SwitchOpponentAthletesOutlines(bool isOn)
        {
            foreach (var athlete in _opponentAthletes)
                athlete.MaterialController.SwitchOutline(isOn);
        }
        
        private void PlayerAthleteSelectionChange(AthleteBehaviour selectedAthlete, bool isSelected)
        {
            if (isSelected)
            {
                selectedAthlete.MaterialController.Highlight(true);

                if (selectedAthlete.HasTheBall)
                    ball.GraphicsController.Highlight(true);
                return;                
            }
            selectedAthlete.MaterialController.Highlight(false);
            
            ball.GraphicsController.Highlight(false);
        }
        
        private void OpponentAthleteSelectionChange(AthleteBehaviour selectedAthlete, bool isSelected)
        {
        }

    }
}