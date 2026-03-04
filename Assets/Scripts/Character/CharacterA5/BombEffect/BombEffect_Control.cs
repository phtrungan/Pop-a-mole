using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombEffect_Control : CharacterControl
{
    public FSM_BombEffect_SmokeState bombEffect_SmokeState;
    public FSM_BombEffect_ExplodeState bombEffect_ExplodeState;
    public FSM_BombEffect_DisappearState bombEffect_DisappearState;
    private RectTransform rectTransform;
    public override void Setup(ConfigCharacterRecord cf = null)
    {
        bombEffect_SmokeState.parent = this;
        bombEffect_ExplodeState.parent = this;
        bombEffect_DisappearState.parent = this;
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = Vector2.zero;

        GotoState(bombEffect_ExplodeState);
    }
    
}
