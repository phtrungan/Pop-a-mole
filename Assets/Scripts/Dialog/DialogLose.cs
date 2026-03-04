using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogLose : MainDialog
{

    public override void Setup(DialogParam param)
    {

    }

    public void OnBackToBase()
    {
        DialogManager.instance.HideDialog(this.dialogIndex, null);
        Time.timeScale = 1;
        LoadSceneManager.instance.LoadSceneByName("Buffer", () =>
        {
            ViewManager.instance.OnSwitchView(ViewIndex.MapView);
        });
    }

    public void PlayAgain()
    {
        DialogManager.instance.HideDialog(this.dialogIndex, null);
        Time.timeScale = 1;
        LoadSceneManager.instance.LoadSceneByName("Ingame", () =>
        {
            ViewManager.instance.OnSwitchView(ViewIndex.EmptyView);
        });
    }
}
