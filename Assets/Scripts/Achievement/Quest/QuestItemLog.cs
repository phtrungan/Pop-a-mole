using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestItemLog : MonoBehaviour
{
    protected ConfigQuestRecord cf;
    public void Setup(ConfigQuestRecord cf)
    {
        this.cf = cf;
        QuestManager.instance.OnLogQuestEvent += OnLogQuestEvent;
    }

    private void OnLogQuestEvent(QuestLogData obj)
    {
        if (obj.questType == cf.QuestType_)
        {
            CheckQuestLogoData(obj.data);
        }
    }

    public virtual void CheckQuestLogoData(object data)
    {

    }
}
