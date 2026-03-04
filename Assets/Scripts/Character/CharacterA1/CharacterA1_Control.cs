using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA1_Control : CharacterControl
{
    public FSM_CharacterA1_HitState characterA1_HitState;
    public FSM_CharacterA1_HurtState characterA1_HurtState;
    public FSM_CharacterA1_IdleState characterA1_IdleState;
    public FSM_CharacterA1_MoveState characterA1_MoveState;
    public FSM_CharacterA1_HideState characterA1_HideState;
    public FSM_CharacterA1_PeakState characterA1_PeakState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA1_HitState.parent = this;
        characterA1_HurtState.parent = this;
        characterA1_IdleState.parent = this;
        characterA1_MoveState.parent = this;
        characterA1_HideState.parent = this;
        characterA1_PeakState.parent = this;
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA1_HitState);
        }
    }
    public override void OnDone()
    {
        GotoState(characterA1_MoveState);
    }

}
