using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FSMSystem : MonoBehaviour
{
    public FSMState currentState;
    public void GotoState(FSMState newState)
    {
        if (currentState != null)
            currentState.OnExit();
        currentState = newState;
        currentState.OnEnter();
    }
    public void GotoState(FSMState newState,object data)
    {
        if (currentState != null)
            currentState.OnExit();
        currentState = newState;
        currentState.OnEnter(data);
    }
    // Start is called before the first frame update
    // Update is called once per frame
    private void Update()
    {
        if (currentState != null)
            currentState.OnUpdate();
        OnSystemUpdate();
    }
    private void LateUpdate()
    {
        currentState?.OnLateUpdate();
        OnSystemLateUpdate();
    }
    private void FixedUpdate()
    {
        currentState?.OnFixedUpdate();
        OnSystemFixedUpdate();
    }
    /// <summary>
    /// option Unity mess Update for child
    /// </summary>
    public virtual void OnSystemUpdate() { }
    /// <summary>
    /// option Unity mess LateUpdate for child
    /// </summary>
    public virtual void OnSystemLateUpdate() { }
    /// <summary>
    /// option Unity mess FixedUpdate for child
    /// </summary>
    public virtual void OnSystemFixedUpdate() { }
    public void OnMidleAnimationEvent()
    {
        currentState?.OnMidleAnimationEvent();
    }
    public void OnEnterAnimationEvent()
    {
        currentState?.OnEnterAnimationEvent();
    }
    public void OnExitAnimationEvent()
    {
        currentState?.OnExitAnimationEvent();
    }
}
