using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion.AIBehaviours
{
    class GoalKeeperBehaviour : AthleteAI
    {
        private List<AthleteBehaviour> _opponentsInPressureArea;
        
        public GoalKeeperBehaviour(LocalPlayer player, FieldGridController gridController, List<AthleteBehaviour> myAthletes, List<AthleteBehaviour> opponentAthletes, AthleteBehaviour athlete) : base(player, gridController, myAthletes, opponentAthletes, athlete)
        {
        }
        
        public override void SetBehaviour()
        {
            if (player.CurrentTeamRole != TeamRole.Attacker && player.CurrentTeamRole != TeamRole.GoalKick) return;
            if (!athlete.HasTheBall) return;
            
            SetAttackBehaviourWithBall();
        }

        protected override void SetAttackBehaviourWithBall()
        {
            var newPassAction = new LongPass(athlete.Owner, athlete, myAthletes.FirstOrDefault(t => t != athlete));
            player.AddTurnAction(newPassAction);
        }
        
        protected override void SetAttackBehaviourWithoutBall()
        {
        }
        protected override void SetDefenseBehaviour()
        {
        }
    }
}