using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BootLoader : Singleton<BootLoader>
{
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        //AudioController.instance.PlayAudio(AudioType.ST_01, true, 1.0f);
        ConfigManager.instance.InitConfig(InitConfigDone);
    }

    private void InitConfigDone()
    {
        DataAPIController.instance.InitData(InitDataDone);
    }
    private void InitDataDone(bool isNew)
    {
        //TutorialManager.instance.InitTutorial(isNew);
        LoadSceneManager.instance.LoadSceneByName("Buffer", null);
    }
}
