using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA3_HurtState : FSMState
{
    [NonSerialized]
    public CharacterA3_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Hit", true);
        timeCount = 0f;
        timeDelay = 0.2f;
    }
    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.GotoState(parent.characterA3_PeakState);
        }
    }
}
