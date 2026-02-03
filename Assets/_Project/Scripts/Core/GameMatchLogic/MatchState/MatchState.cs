using System.Collections;
using TS._Project.Scripts.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState
{
    [System.Serializable]
    public abstract class MatchState
    {
        protected MatchStateController stateController;
        
        protected MatchState(MatchStateController stateController)
        {
            this.stateController = stateController;
        }
        
        public bool IsStateRunning { get; protected set; }
        protected bool Interrupted { get; set; }
        
        public virtual void EnterState()
        {
            IsStateRunning = true;
            Interrupted = false;
        }

        public abstract IEnumerator ExecuteState();

        public virtual void ExitState()
        {
            IsStateRunning = false;
        }

        public virtual void InterruptState()
        {
            Interrupted = true;
        }
    }
}