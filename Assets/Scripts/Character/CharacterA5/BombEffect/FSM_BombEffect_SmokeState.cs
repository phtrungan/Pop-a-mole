using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_BombEffect_SmokeState : FSMState
{
    [NonSerialized]
    public BombEffect_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Smoke", true);
        timeCount = 0f;
        timeDelay = 3f;
    }

    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.GotoState(parent.bombEffect_DisappearState);
        }
    }
}
