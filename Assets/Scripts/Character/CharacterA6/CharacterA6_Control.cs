using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA6_Control : CharacterControl
{
    public FSM_CharacterA6_HitState characterA6_HitState;
    public FSM_CharacterA6_HurtState characterA6_HurtState;
    public FSM_CharacterA6_IdleState characterA6_IdleState;
    public FSM_CharacterA6_MoveState characterA6_MoveState;
    public FSM_CharacterA6_HideState characterA6_HideState;
    public FSM_CharacterA6_PeakState characterA6_PeakState;
    public FSM_CharacterA6_SkillState characterA6_SkillState;
    public FSM_CharacterA6_TransformState characterA6_TransformState;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA6_HitState.parent = this;
        characterA6_HurtState.parent = this;
        characterA6_IdleState.parent = this;
        characterA6_MoveState.parent = this;
        characterA6_HideState.parent = this;
        characterA6_PeakState.parent = this;
        characterA6_SkillState.parent = this;
        characterA6_TransformState.parent = this;
    }
    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y && currentState == characterA6_PeakState)
        {
            GotoState(characterA6_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA6_IdleState);
    }


}
