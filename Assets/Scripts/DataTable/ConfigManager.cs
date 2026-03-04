using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigManager : Singleton<ConfigManager>
{

    [HideInInspector]
    public ConfigMission configMission;

    [HideInInspector]
    public ConfigCharacter configCharacter;

    [HideInInspector]
    public ConfigQuest configQuest;

    public void InitConfig(Action callback)
    {        
        StartCoroutine(LoadConfig(callback));
    }

    IEnumerator LoadConfig(Action callback)
    {
        configMission = Resources.Load("DataTable/ConfigMission", typeof(ScriptableObject)) as ConfigMission;
        yield return new WaitUntil(() => configMission != null);

        configCharacter = Resources.Load("DataTable/ConfigCharacter", typeof(ScriptableObject)) as ConfigCharacter;
        yield return new WaitUntil(() => configCharacter != null);

        configQuest = Resources.Load("DataTable/ConfigQuest", typeof(ScriptableObject)) as ConfigQuest;
        yield return new WaitUntil(() => configQuest != null);

        callback?.Invoke();
        
    }


}
