using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[Serializable]
public class FSM_CharacterA1_IdleState : FSMState
{
    [NonSerialized]
    public CharacterA1_Control parent;

    public override void OnEnter()
    {

        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
    }    

    public override void OnFixedUpdate()
    {
        if(parent.gameManager.isWait == true)
        {
            parent.GotoState(parent.characterA1_MoveState);
        }     
    }
}
