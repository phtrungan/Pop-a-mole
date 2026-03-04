using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ConfigQuestRecord
{
    //id	name	description	achievemenType	number	reward	icon

    [SerializeField]
    private int id;
    public int ID
    {
        get
        {
            return id;
        }
    }

    [SerializeField]
    private string name;
    public string Name
    {
        get
        {
            return name;
        }
    }

    [SerializeField]
    private string description;
    public string Description
    {
        get
        {
            return description;
        }
    }

    [SerializeField]
    private QuestType questType;
    public QuestType QuestType_
    {
        get
        {
            return questType;
        }
    }

    [SerializeField]
    private int number;
    public int Number
    {
        get
        {
            return number;
        }
    }

    [SerializeField]
    private string reward;
    public List<ItemData> Reward
    {
        get
        {
            List<ItemData> items = new List<ItemData>();
            string[] array = reward.Split(';');
            foreach (string e in array)
            {
                string[] s = e.Split(":");
                ItemData data = new ItemData();
                data.idItem = int.Parse(s[0]);
                data.number = int.Parse(s[1]);
                items.Add(data);
            }
            return items;
        }
    }

    [SerializeField]
    private string icon;
    public string Icon
    {
        get
        {
            return icon;
        }
    }
}

public class ConfigQuest : BYDataTable<ConfigQuestRecord>
{
    public override void SetCompareObject()
    {
        recoreCompare = new ConfigCompareKey<ConfigQuestRecord>("id");
    }

    public List<ConfigQuestRecord> GetAllQuestRecord()
    {
        return records;
    }

}
