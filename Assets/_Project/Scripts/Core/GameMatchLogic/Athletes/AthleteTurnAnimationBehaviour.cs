using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public class AthleteTurnAnimationBehaviour : StateMachineBehaviour
    {
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
        }

        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            animator.GetComponentInParent<AthleteBehaviour>().TurnAroundRoot();
        }
    }
}