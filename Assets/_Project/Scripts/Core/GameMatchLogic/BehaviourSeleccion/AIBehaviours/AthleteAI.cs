using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;

namespace TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion.AIBehaviours
{
    public abstract class AthleteAI
    {
        protected LocalPlayer player;
        protected  FieldGridController gridController;
        protected  List<AthleteBehaviour> myAthletes;
        protected  List<AthleteBehaviour> opponentAthletes;
        protected  AthleteBehaviour athlete;

        protected AthleteAI(LocalPlayer player, FieldGridController gridController, List<AthleteBehaviour> myAthletes, List<AthleteBehaviour> opponentAthletes, AthleteBehaviour athlete)
        {
            this.player = player;
            this.gridController = gridController;
            this.myAthletes = myAthletes;
            this.opponentAthletes = opponentAthletes;
            this.athlete = athlete;
        }

        public abstract void SetBehaviour();
        protected abstract void SetDefenseBehaviour();
        protected abstract void SetAttackBehaviourWithBall();
        protected abstract void SetAttackBehaviourWithoutBall();
    }
}