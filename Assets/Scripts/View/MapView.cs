using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapView : MainView
{
    public List<ConfigMissionRecord> lsConfigMission;
    public List<MapPosBtn> lsMapPosBtn;
    public ConfigMissionRecord currentConfigMission;

    public override void Setup(ViewParam param)
    {
        DataAPIController.instance.GetAllQuestProgress();
        lsConfigMission = ConfigManager.instance.configMission.GetAllRecord();
        currentConfigMission = ConfigManager.instance.configMission.GetMissionRecord(DataAPIController.instance.GetMap());
        for(int i = 0; i <lsConfigMission.Count; i++)
        {
            lsMapPosBtn[i].Setup(lsConfigMission[i]);
        }
        DialogMapViewParam dialogMapViewParam = new DialogMapViewParam();
        dialogMapViewParam.configMission = currentConfigMission;
        DialogManager.instance.ShowDialog(DialogIndex.DialogMap, dialogMapViewParam);
    }
}
