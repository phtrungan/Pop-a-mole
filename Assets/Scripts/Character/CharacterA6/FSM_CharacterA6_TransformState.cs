using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA6_TransformState : FSMState
{
    [NonSerialized]
    public CharacterA6_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.gameManager.isWait = false;
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Transform", true);
        timeCount = 0f;
        timeDelay = UnityEngine.Random.Range(parent.peakTime * 0.7f, parent.peakTime * 1.4f);
    }

    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.startPosition, parent.moveSpeed * Time.deltaTime);
            if (parent.charRectTransform.anchoredPosition.y == parent.startPosition.y)
            {
                parent.isDone = true;
                parent.GotoState(parent.characterA6_IdleState);
            }            
        }
    }
}
