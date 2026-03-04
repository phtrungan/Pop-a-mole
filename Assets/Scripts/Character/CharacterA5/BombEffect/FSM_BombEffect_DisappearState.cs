using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FSM_BombEffect_DisappearState : FSMState
{
    [NonSerialized]
    public BombEffect_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Disappear", true);
    }

    public override void OnFixedUpdate()
    {

    }
}
