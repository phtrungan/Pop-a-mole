using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA7_Control : CharacterControl
{
    public FSM_CharacterA7_HitState characterA7_HitState;
    public FSM_CharacterA7_HurtState characterA7_HurtState;
    public FSM_CharacterA7_IdleState characterA7_IdleState;
    public FSM_CharacterA7_MoveState characterA7_MoveState;
    public FSM_CharacterA7_HideState characterA7_HideState;
    public FSM_CharacterA7_PeakState characterA7_PeakState;
    public FSM_CharacterA7_SkillState characterA7_SkillState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA7_HitState.parent = this;
        characterA7_HurtState.parent = this;
        characterA7_IdleState.parent = this;
        characterA7_MoveState.parent = this;
        characterA7_HideState.parent = this;
        characterA7_SkillState.parent = this;
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA7_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA7_IdleState);
    }
}
