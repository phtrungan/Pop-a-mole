using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogMap : MainDialog
{
    public Text title;
    public Image expProgress;
    public Text expTextProgress;
    public Button playBtn;
    public ConfigMissionRecord cf;

    public override void Setup(DialogParam param)
    {        
        DialogMapViewParam dialogMapViewParam = (DialogMapViewParam)param;
        cf = dialogMapViewParam.configMission;
        title.text = cf.Name.ToString();
        float percent = (float) DataAPIController.instance.GetExperience() / cf.Experience;
        expTextProgress.text = (percent * 100).ToString() + " %";
        expProgress.rectTransform.sizeDelta = new Vector2(400 * percent, 57);

        if(cf.ID != DataAPIController.instance.GetMap())
        {
            playBtn.gameObject.SetActive(false);
        }
        else
        {
            playBtn.gameObject.SetActive(true);
        }
    }

    public void PlayMap()
    {
        LoadSceneManager.instance.LoadSceneByName("Ingame", () =>
        {
            ViewManager.instance.OnSwitchView(ViewIndex.EmptyView);
        });
        DataAPIController.instance.PayEnergy(cf.EnergyPay);
        HideMapDialog();
    }

    public void HideMapDialog()
    {
        DialogManager.instance.HideDialog(DialogIndex.DialogMap);
    }
}
