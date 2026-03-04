using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapPosBtn : MonoBehaviour
{
    public Text nameMap;
    public Image background01;
    public Image background02;
    public ConfigMissionRecord configMission;

    public void Setup (ConfigMissionRecord cf)
    {
        configMission = cf;
        nameMap.text = cf.Avatar.ToString ();
        int currentMapLv = DataAPIController.instance.GetMap();
        if (currentMapLv == cf.ID)
        {
            background01.gameObject.SetActive(true);
            background02.gameObject.SetActive(false);
        }else if(currentMapLv > cf.ID)
        {
            background01.gameObject.SetActive(false);
            background02.gameObject.SetActive(true);
        }
        else
        {
            background01.gameObject.SetActive(true);
            background02.gameObject.SetActive(false);
            background01.color = new Color(0f, 230f, 255f, 255f);
        }
    }

    public void OnShowMapDialog()
    {
        DialogMapViewParam dialogMapViewParam = new DialogMapViewParam();
        dialogMapViewParam.configMission = configMission;
        DialogManager.instance.ShowDialog(DialogIndex.DialogMap, dialogMapViewParam);
    }
}
