using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterA5_SkillState : FSMState
{
    [NonSerialized]
    public CharacterA5_Control parent;
    private float timeCount;
    private float timeDelay;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Skill", true);
        timeCount = 0f;
        timeDelay = 2.9f;
    }
    public override void OnFixedUpdate()
    {
        timeCount += Time.deltaTime;
        if (timeCount >= timeDelay)
        {
            parent.bombEffect_Control.gameObject.SetActive(true);
            
            parent.bombEffect_Control.Setup();
            parent.bombEffect_Control.transform.SetParent(GameManager.instance.lsHole_Mask[parent.holeIndexes].transform);
            parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.startPosition, parent.moveSpeed * Time.deltaTime);
            if (parent.charRectTransform.anchoredPosition.y == parent.startPosition.y)
            {
                parent.isDone = true;
                parent.GotoState(parent.characterA5_IdleState);
            }
        }
    }
}
