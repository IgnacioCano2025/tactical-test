using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public interface IAthletesAnimationsSequencer
    {
    }
    
    public class AthletesAnimationsSequencer : MonoBehaviour, IAthletesAnimationsSequencer, ILateGameObjectInitializer
    {
        [SerializeField] private LocalPlayer _player;
        [SerializeField] private LocalPlayer _opponent;
        [SerializeField] private BallBehaviour _ball;
        
        private List<AthleteBehaviour> _playerAthletes;
        private List<AthleteBehaviour> _opponentAthletes;

        private List<Task> _turningTasks;
        public void LateInitialize()
        {
            ServiceLocator.Instance.RegisterService<IAthletesAnimationsSequencer>(this);

            _playerAthletes = _player.GetAthletesOnThePitch();
            _playerAthletes.RemoveAll(t => t.Data.Role == AthleteRole.Goalkeeper);
            
            _opponentAthletes = _opponent.GetAthletesOnThePitch();
            _opponentAthletes.RemoveAll(t => t.Data.Role == AthleteRole.Goalkeeper);

            _turningTasks = new List<Task>();
        }
        
        
        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IAthletesAnimationsSequencer>();
        }

        public async Task TurnAroundAthletes()
        {
            await ExecuteTurnAroundAthletes(_playerAthletes, _ball.transform.position);
        }

        public async Task TurnAroundAfterGoal()
        {
            var direction = _playerAthletes[0].Owner.CurrentFieldSide == FieldSide.Left
                ? Vector3.forward
                : Vector3.back;
            
            await ExecuteTurnAroundAthletes(_playerAthletes, direction*1000);
        }
        
        private async Task ExecuteTurnAroundAthletes(List<AthleteBehaviour> athletesToTurn, Vector3 targetPosition)
        {
            _turningTasks.Clear();
            
            foreach (var athlete in athletesToTurn)
            {
                HandleAthleteTurn(athlete, targetPosition);
            }

            /*
            foreach (var athlete in _opponentAthletes)
            {
                HandleAthleteTurn(athlete);
            }*/
            
            await Task.WhenAll(_turningTasks);
        }

        private void HandleAthleteTurn(AthleteBehaviour athlete, Vector3 targetPosition)
        {
            float dotResult = 0;
            Vector3 forward = Vector3.forward;
            Vector3 toOther = (targetPosition - athlete.transform.position).normalized;

            if (athlete.FacingDirection == AthleteFacingDirection.Left)
            {
                forward = Vector3.back;
            }

            dotResult = Vector3.Dot(forward, toOther);

            bool alreadyRotated = HandleTurnWhenInSameLine(athlete, targetPosition);

            if (!(dotResult < 0f) || alreadyRotated) return;

            _turningTasks.Add(athlete.TurnAround());
        }

        private bool HandleTurnWhenInSameLine(AthleteBehaviour athlete, Vector3 targetPosition)
        {
            float athleteZPosition = athlete.CurrentTile.WorldPosition.z;
            float ballZPosition = targetPosition.z;
            float delta = ballZPosition - athleteZPosition; 
            
            if (!(delta > -0.5 && delta < 0.5))
                return false;

            TeamRole fakeTeamRole = athlete.Owner.CurrentTeamRole;
            if (_playerAthletes.Any(t => t.HasTheBall))
                fakeTeamRole = TeamRole.Attacker;
            else
                fakeTeamRole = TeamRole.Defender;
            
            if (fakeTeamRole == TeamRole.Attacker)
            {
                if (IsAthleteFacingTowardsOpponentsGoal(athlete))
                    return false;
                
                _turningTasks.Add(athlete.TurnAround());
                return true;
            }

            if (fakeTeamRole == TeamRole.Defender)
            {
                if (!IsAthleteFacingTowardsOpponentsGoal(athlete))
                    return false;
                _turningTasks.Add(athlete.TurnAround());
                return true;
            }

            return false;
        }

        private bool IsAthleteFacingTowardsOpponentsGoal(AthleteBehaviour athlete)
        {
            return athlete.Owner.CurrentFieldSide switch
            {
                FieldSide.Left => athlete.FacingDirection == AthleteFacingDirection.Right,
                FieldSide.Right => athlete.FacingDirection == AthleteFacingDirection.Left,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}