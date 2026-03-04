using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum DialogIndex
{
    None,
    DialogVictory,
    DialogLose,
    DialogMap,
    DialogComplete
}
public class DialogParam
{

}
public class DialogConfig
{
    public static DialogIndex[] dialogIndices = {
            DialogIndex.DialogVictory,
            DialogIndex.DialogLose,
            DialogIndex.DialogMap,
            DialogIndex.DialogComplete
    };
}

public class DialogMapViewParam : DialogParam
{
    public ConfigMissionRecord configMission;
}







