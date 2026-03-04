using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainDialogAnimation : MonoBehaviour
{
    private RectTransform rectTransform;
    private void Awake()
    {
        rectTransform = gameObject.GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.zero;
    }
    // Start is called before the first frame update
    public virtual void OnShowDialog(Action callBack)
    {
        rectTransform.DOScale(1, 0.25f).SetEase(Ease.InQuint).OnComplete(() =>
        {

            callBack?.Invoke();

        }).SetUpdate(true);

    }
    public virtual void OnHideDialog(Action callBack)
    {
        rectTransform.DOScale(0, 0.1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {

            callBack?.Invoke();

        }).SetUpdate(true);

    }
}
