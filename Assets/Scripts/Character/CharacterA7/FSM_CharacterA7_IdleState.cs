using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[Serializable]
public class FSM_CharacterA7_IdleState : FSMState
{
    [NonSerialized]
    public CharacterA7_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
    }

    public override void OnFixedUpdate()
    {
        if (parent.gameManager.isWait == true)
        {
            parent.GotoState(parent.characterA7_MoveState);
        }

    }
}
