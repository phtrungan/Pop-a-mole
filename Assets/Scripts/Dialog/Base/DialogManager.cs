using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogManager : SingletonMono<DialogManager>
{
    [SerializeField] Transform anchorDialog;
    private Dictionary<DialogIndex, MainDialog> dicDialog = new Dictionary<DialogIndex, MainDialog>();
    private List<MainDialog> lsDialog = new List<MainDialog>();

    // Start is called before the first frame update
    void Start()
    {
        foreach (DialogIndex dialogIndex in DialogConfig.dialogIndices)
        {
            //1. create Dialog

            string nameDialog = dialogIndex.ToString();
            GameObject dialogObject = Instantiate(Resources.Load("Dialog/" + nameDialog, typeof(GameObject))) as GameObject;
            dialogObject.transform.SetParent(anchorDialog, false);
            MainDialog mainDialog = dialogObject.GetComponent<MainDialog>();
            dicDialog.Add(dialogIndex, mainDialog);
            dialogObject.SetActive(false);
        }
    }
    public void ShowDialog(DialogIndex index, DialogParam param = null, Action callback = null)
    {
        MainDialog dialog = dicDialog[index];

        if (!lsDialog.Contains(dialog))
        {
            lsDialog.Add(dialog);
            // make this dialog show overlay
            dialog.gameObject.SetActive(true);
            dialog.Setup(param);

            dialog.GetComponent<RectTransform>().SetAsLastSibling();
            DialogCallBack dialogCallback = new DialogCallBack();
            dialogCallback.callBack = callback;
            dialog.SendMessage("ShowDialog", dialogCallback);
        }

    }
    public void HideDialog(DialogIndex index, Action callback = null)
    {
        MainDialog dialog = dicDialog[index];
        //Debug.LogError("DialogIndex " + index);
        if (lsDialog.Contains(dialog))
        {
            lsDialog.Remove(dialog);
            // make this dialog show overlay

            DialogCallBack dialogCallback = new DialogCallBack();
            dialogCallback.callBack = () => {
                dialog.gameObject.SetActive(false);
                callback?.Invoke();
            };
            dialog.SendMessage("HideDialog", dialogCallback);
        }
    }
    public void HideAllDialog()
    {
        foreach (MainDialog e in lsDialog)
        {
            DialogCallBack dialogCallback = new DialogCallBack();
            dialogCallback.callBack = () => {
                e.gameObject.SetActive(false);
            };
            e.SendMessage("HideDialog", dialogCallback);
        }
        lsDialog.Clear();

    }
}
public class DialogCallBack
{
    public Action callBack;
}