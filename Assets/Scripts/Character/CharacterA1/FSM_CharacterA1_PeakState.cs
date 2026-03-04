using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA1_PeakState : FSMState
{
    [NonSerialized]
    public CharacterA1_Control parent;
    private float timeCount;
    private float timeDelay;


    public override void OnEnter()
    {
        parent.gameManager.isWait = false;
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
        timeCount = 0f;
        timeDelay = UnityEngine.Random.Range(parent.peakTime * 0.7f , parent.peakTime * 1.4f);
    }

    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.GotoState(parent.characterA1_HideState);
        }
    }
}
