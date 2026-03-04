using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogComplete : MainDialog
{
    public override void Setup(DialogParam param)
    { 
    
    }

    public void OnBackToBase()
    {
        LoadSceneManager.instance.LoadSceneByName("Buffer", () =>
        {
            ViewManager.instance.OnSwitchView(ViewIndex.EventsView);
        });
        DialogManager.instance.HideDialog(this.dialogIndex, null);

    }
}
