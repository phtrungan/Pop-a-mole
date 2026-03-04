using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA3_MoveState : FSMState
{
    [NonSerialized]
    public CharacterA3_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Move", true);
    }

    public override void OnFixedUpdate()
    {
        parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.peakPosition, parent.moveSpeed * Time.deltaTime);
        if (parent.charRectTransform.anchoredPosition.y == parent.peakPosition.y)
        {
            parent.GotoState(parent.characterA3_PeakState);
        }
    }
}
