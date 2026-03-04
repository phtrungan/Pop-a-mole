using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum QuestType
{
    TopPoper = 1,
    TopFinder = 2
}

public class QuestLogData
{
    public QuestType questType;
    public object data;
}

public class QuestManager : Singleton<QuestManager>
{
    public event Action<QuestLogData> OnLogQuestEvent;
    public void LogQuest(QuestLogData data)
    {
        OnLogQuestEvent?.Invoke(data);
    }
}
