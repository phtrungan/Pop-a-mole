using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA7_HideState : FSMState
{
    [NonSerialized]
    public CharacterA7_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Move", true);
    }
    public override void OnFixedUpdate()
    {
        parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.startPosition, parent.moveSpeed * Time.deltaTime);
        if (parent.charRectTransform.anchoredPosition.y == parent.startPosition.y)
        {
            parent.isDone = true;
            parent.GotoState(parent.characterA7_IdleState);
        }
    }
}
