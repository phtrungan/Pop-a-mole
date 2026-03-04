using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterB1_Control : CharacterControl
{
    public FSM_CharacterB1_HitState characterB1_HitState;
    public FSM_CharacterB1_HurtState characterB1_HurtState;
    public FSM_CharacterB1_IdleState characterB1_IdleState;
    public FSM_CharacterB1_MoveState characterB1_MoveState;
    public FSM_CharacterB1_HideState characterB1_HideState;
    public FSM_CharacterB1_PeakState characterB1_PeakState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterB1_HitState.parent = this;
        characterB1_HurtState.parent = this;
        characterB1_IdleState.parent = this;
        characterB1_MoveState.parent = this;
        characterB1_HideState.parent = this;
        characterB1_PeakState.parent = this;

        GotoState(characterB1_IdleState);
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterB1_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterB1_IdleState);
    }
}
