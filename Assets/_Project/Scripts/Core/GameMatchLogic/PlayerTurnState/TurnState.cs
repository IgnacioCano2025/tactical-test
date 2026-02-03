using System.Collections;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState
{
    [System.Serializable]
    public abstract class TurnState
    {
        protected readonly PlayerTurnStatesController statesController;
        protected readonly LocalPlayer player;
        protected readonly UIPlayerActionsController uiController;
        protected readonly IEnergyCostProvider energyCostProvider;
        
        protected TurnState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController)
        {
            this.statesController = statesController;
            this.player = player;
            this.uiController = uiController;
            energyCostProvider = ServiceLocator.Instance.GetService<IEnergyCostProvider>();
        }

        public abstract void EnterState();

        public virtual IEnumerator ExecuteState()
        {
            yield break;
        }

        public abstract void ExitState();

        public virtual void Confirm()
        {
            Debug.Log("Confirm State");
        }
        
        public virtual void Cancel()
        {
            Debug.Log("Cancel State");
        }

        public virtual void GoBack()
        {
        }
    }
}