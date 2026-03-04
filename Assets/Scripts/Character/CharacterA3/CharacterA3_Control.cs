using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA3_Control : CharacterControl
{
    public FSM_CharacterA3_HitState characterA3_HitState;
    public FSM_CharacterA3_HurtState characterA3_HurtState;
    public FSM_CharacterA3_IdleState characterA3_IdleState;
    public FSM_CharacterA3_MoveState characterA3_MoveState;
    public FSM_CharacterA3_HideState characterA3_HideState;
    public FSM_CharacterA3_PeakState characterA3_PeakState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA3_HitState.parent = this;
        characterA3_HurtState.parent = this;
        characterA3_IdleState.parent = this;
        characterA3_MoveState.parent = this;
        characterA3_HideState.parent = this;
        characterA3_PeakState.parent = this;
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA3_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA3_IdleState);
    }
}
