using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FSMAnimState : StateMachineBehaviour
{
    private FSMSystem fSMSystem;
    public float timeMiddle;
    private float timeCount;
    private bool isMiddle;
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timeCount = 0;
        isMiddle = false;
        if (fSMSystem == null)
            fSMSystem = animator.GetComponentInParent<FSMSystem>();
        fSMSystem.OnEnterAnimationEvent();
        base.OnStateEnter(animator, stateInfo, layerIndex);
    }
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timeCount += Time.deltaTime;
        if (timeCount>= timeMiddle&&!isMiddle)
        {
           
            isMiddle = true;
            fSMSystem.OnMidleAnimationEvent();
        }
        base.OnStateUpdate(animator, stateInfo, layerIndex);
    }
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
        fSMSystem.OnExitAnimationEvent();
        base.OnStateExit(animator, stateInfo, layerIndex);
    }
}
