using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//id	name	scenceName	avatar	mouseNumberID	moustTarget	roundTime	experience	goldReward	expReward	energyPay	ticketReward

[Serializable]
public class ConfigMissionRecord
{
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
    private string scenceName;
    public string ScenceName
    {
        get
        {
            return scenceName;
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
    private string mouseNumberID;
    public List<int> MouseNumberID
    {
        get
        {
            List<int> ci = new List<int>();
            string[] s = mouseNumberID.Split(';');
            foreach (string e in s)
            {
                int w = int.Parse(e);
                ci.Add(w);
            }
            return ci;
        }
    }

    [SerializeField]
    private int moustTarget;
    public int MoustTarget
    {
        get
        {
            return moustTarget;
        }
    }

    [SerializeField]
    private int roundTime;
    public int RoundTime
    {
        get
        {
            return roundTime;
        }
    }

    [SerializeField]
    private int experience;
    public int Experience
    {
        get
        {
            return experience;
        }
    }

    [SerializeField]
    private int goldReward;
    public int GoldReward
    {
        get
        {
            return goldReward;
        }
    }

    [SerializeField]
    private int expReward;
    public int ExpReward
    {
        get
        {
            return expReward;
        }
    }

    [SerializeField]
    private int energyPay;
    public int EnergyPay
    {
        get
        {
            return energyPay;
        }
    }

    [SerializeField]
    private int ticketReward;
    public int TicketReward
    {
        get
        {
            return ticketReward;
        }
    }
}

public class ConfigMission : BYDataTable<ConfigMissionRecord>
{
    public override void SetCompareObject()
    {
        recoreCompare = new ConfigCompareKey<ConfigMissionRecord>("id");
    }

    public ConfigMissionRecord GetMissionRecord(int id)
    {
        return records.Where(x => x.ID == id).Single<ConfigMissionRecord>();
    }
}
