using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA2_Control : CharacterControl
{
    public FSM_CharacterA2_HitState characterA2_HitState;
    public FSM_CharacterA2_HurtState characterA2_HurtState;
    public FSM_CharacterA2_IdleState characterA2_IdleState;
    public FSM_CharacterA2_MoveState characterA2_MoveState;
    public FSM_CharacterA2_HideState characterA2_HideState;
    public FSM_CharacterA2_PeakState characterA2_PeakState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA2_HitState.parent = this;
        characterA2_IdleState.parent = this;
        characterA2_MoveState.parent = this;
        characterA2_HideState.parent = this;
        characterA2_PeakState.parent = this;
        characterA2_HurtState.parent = this;
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA2_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA2_IdleState);
    }
}
