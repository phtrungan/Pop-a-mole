using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class FSM_CharacterA3_HitState : FSMState
{
    [NonSerialized]
    public CharacterA3_Control parent;

    public override void OnEnter()
    {
        parent.skeletonGraphic.AnimationState.SetAnimation(0, "Hit", true);
        Scene currentScene = SceneManager.GetActiveScene();
        if(currentScene.name == "Ingame")
        {
            GameManager.instance.AddScore(parent.configCharacter.Count);
        }
        else if (currentScene.name == "Event246")
        {
            GameEvent246Manager.instance.AddScore(1);
        }
        
    }
    public override void OnFixedUpdate()
    {
        if (parent.hp <= 0)
        {
            parent.charRectTransform.anchoredPosition = Vector2.MoveTowards(parent.charRectTransform.anchoredPosition, parent.startPosition, parent.moveSpeed * Time.deltaTime);

            if (parent.charRectTransform.anchoredPosition.y == parent.startPosition.y)
            {
                parent.isDone = true;
                parent.hp = parent.configCharacter.HP;
                parent.GotoState(parent.characterA3_IdleState);
            }
            else
            {
                parent.hp -= 1;
                parent.GotoState(parent.characterA3_HurtState);
            }
        }
    }
}
