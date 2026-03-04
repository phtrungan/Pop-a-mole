using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA6_SkillState : FSMState
{
    [NonSerialized]
    public CharacterA6_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Skill", true);
        timeCount = 0f;
        timeDelay = 0.5f;
    }
    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.GotoState(parent.characterA6_TransformState);
        }
    }
}
