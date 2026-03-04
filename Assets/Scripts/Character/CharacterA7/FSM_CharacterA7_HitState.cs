using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA7_HitState : FSMState
{
    [NonSerialized]
    public CharacterA7_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Hit", true);
        GameManager.instance.AddScore(parent.configCharacter.Count);
    }
    public override void OnFixedUpdate()
    {
        if (parent.hp <= 0)
        {
            parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.startPosition, parent.moveSpeed * Time.deltaTime);

            if (parent.charRectTransform.anchoredPosition.y == parent.startPosition.y)
            {
                parent.isDone = true;
                parent.hp = parent.configCharacter.HP;
                parent.GotoState(parent.characterA7_IdleState);
            }
        }
        else
        {
            parent.hp -= 1;
            parent.GotoState(parent.characterA7_HurtState);
        }
    }
}
