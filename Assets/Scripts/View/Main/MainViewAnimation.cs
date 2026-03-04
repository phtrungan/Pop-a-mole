using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainViewAnimation : MonoBehaviour
{
    public virtual void OnShowAnim(Action callback)
    {
        gameObject.GetComponent<CanvasGroup>().DOFade(1f, 0.3f).OnComplete(() => {

            callback?.Invoke();
        });
    }
    public virtual void OnHideAnim(Action callback)
    {
        gameObject.GetComponent<CanvasGroup>().DOFade(0, 0.3f).OnComplete(() => {


            callback?.Invoke();
        });
    }
    private void Reset()
    {
        gameObject.GetComponent<CanvasGroup>().alpha = 0;
        gameObject.name = "MainViewAnimation";
    }
}
