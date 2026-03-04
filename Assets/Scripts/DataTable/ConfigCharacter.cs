using System;
using System.Linq;
using UnityEngine;

//charID	name	prefab	avatar	hp	peakTime	count

[Serializable]
public class ConfigCharacterRecord
{
    [SerializeField]
    private int charID;
    public int CharID
    {
        get
        {
            return charID;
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
    private string prefab;
    public string Prefab
    {
        get
        {
            return prefab;
        }
    }

    [SerializeField]
    private string avatar;
    public string Avatar
    {
        get
        {
            return avatar;
        }
    }

    [SerializeField]
    private int hp;
    public int HP
    {
        get
        {
            return hp;
        }
    }

    [SerializeField]
    private int peakTime;
    public int PeakTime
    {
        get
        {
            return peakTime;
        }
    }

    [SerializeField]
    private int count;
    public int Count
    {
        get
        {
            return count;
        }
    }
}

public class ConfigCharacter : BYDataTable<ConfigCharacterRecord>
{
    public override void SetCompareObject()
    {
        recoreCompare = new ConfigCompareKey<ConfigCharacterRecord>("charID");
    }

    public ConfigCharacterRecord getCharacter(int id)
    {
        return records.Where(x => x.CharID == id).FirstOrDefault();
    }
}
