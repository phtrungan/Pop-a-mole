using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_BombEffect_ExplodeState : FSMState
{
    [NonSerialized]
    public BombEffect_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Explode", true);
        timeCount = 0f;
        timeDelay = 2.8f;
    }

    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.GotoState(parent.bombEffect_SmokeState);
        }
    }
}
