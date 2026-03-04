using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA4_Control : CharacterControl
{
    public FSM_CharacterA4_HitState characterA4_HitState;
    public FSM_CharacterA4_HurtState characterA4_HurtState;
    public FSM_CharacterA4_IdleState characterA4_IdleState;
    public FSM_CharacterA4_MoveState characterA4_MoveState;
    public FSM_CharacterA4_HideState characterA4_HideState;
    public FSM_CharacterA4_PeakState characterA4_PeakState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA4_HitState.parent = this;
        characterA4_HurtState.parent = this;
        characterA4_IdleState.parent = this;
        characterA4_MoveState.parent = this;
        characterA4_HideState.parent = this;
        characterA4_PeakState.parent = this;

        //GotoState(characterA1_IdleState);
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA4_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA4_IdleState);
    }
}
