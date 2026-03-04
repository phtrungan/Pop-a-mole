using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_CharacterB1_IdleState : FSMState
{
    [NonSerialized]
    public CharacterB1_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);

    }

    public override void OnFixedUpdate()
    {
        if (parent.gameManager.isWait == true)
        {
            parent.GotoState(parent.characterB1_MoveState);
        }        
    }
}
