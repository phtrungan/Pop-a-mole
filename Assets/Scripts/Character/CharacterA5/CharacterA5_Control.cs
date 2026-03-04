using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterA5_Control : CharacterControl
{
    public FSM_CharacterA5_HitState characterA5_HitState;
    public FSM_CharacterA5_HurtState characterA5_HurtState;
    public FSM_CharacterA5_IdleState characterA5_IdleState;
    public FSM_CharacterA5_MoveState characterA5_MoveState;
    public FSM_CharacterA5_HideState characterA5_HideState;
    public FSM_CharacterA5_PeakState characterA5_PeakState;
    public FSM_CharacterA5_SkillState characterA5_SkillState;
    public BombEffect_Control bombEffect_Control;

    public override void Setup(ConfigCharacterRecord cf)
    {
        base.Setup(cf);
        characterA5_HitState.parent = this;
        characterA5_HurtState.parent = this;
        characterA5_IdleState.parent = this;
        characterA5_MoveState.parent = this;
        characterA5_HideState.parent = this;
        characterA5_PeakState.parent = this;
        characterA5_SkillState.parent = this;
        // transform.position: Vị trí hiện tại của cái Hố
        // Quaternion.identity: Giữ nguyên góc xoay mặc định (không xoay)
        //BombEffect_Control newEffect = Instantiate(bombEffect_Control, gameManager.mouseHidePlace.transform.position, Quaternion.identity);
        // Gộp việc khởi tạo, set vị trí, góc xoay, và gán đối tượng cha vào cùng 1 dòng
        //BombEffect_Control newEffect = Instantiate(bombEffect_Control, transform.position, Quaternion.identity, transform.parent);

        // Tắt nó đi 
        //newEffect.gameObject.SetActive(false);
        //_mouseHidePlace = gameManager.mouseHidePlace.transform;

        bombEffect_Control = Instantiate(Resources.Load("Prefabs/CharA5-BombEffect", typeof(BombEffect_Control))) as BombEffect_Control;
        bombEffect_Control.transform.SetParent(_mouseHidePlace);
        bombEffect_Control.gameObject.SetActive(false);
    }

    public override void OnHit()
    {
        if (charRectTransform.anchoredPosition.y == peakPosition.y)
        {
            GotoState(characterA5_HitState);
        }
    }

    public override void OnDone()
    {
        GotoState(characterA5_IdleState);
    }

}
