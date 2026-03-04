using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainDialog : MonoBehaviour
{
    public DialogIndex dialogIndex;
    public MainDialogAnimation dialogAnimation;
    private void Awake()
    {
        dialogAnimation = gameObject.GetComponentInChildren<MainDialogAnimation>();
    }
    public virtual void Setup(DialogParam param = null)
    {

    }
    private void ShowDialog(DialogCallBack dialogCallBack)
    {
        dialogAnimation.OnShowDialog(() => {
            OnShowDialog();
            dialogCallBack.callBack?.Invoke();
        });
    }
    /// <summary>
    /// override in child
    /// </summary>
    public virtual void OnShowDialog() { }

    private void HideDialog(DialogCallBack DialogCallBack)
    {
        dialogAnimation.OnHideDialog(() => {
            OnHideDialog();
            DialogCallBack.callBack?.Invoke();
        });
    }
    /// <summary>
    /// override in child
    /// </summary>
    public virtual void OnHideDialog() { }

 
}
