using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReloadStateMachine : StateMachineBehaviour
{
    // Start is called before the first frame update
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Character controller = animator.GetComponent<Character>();
        if (controller != null)
        {
            controller.ReloadFinished();
        }
    }
}
