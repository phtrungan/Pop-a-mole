using System;
using System.Collections.Generic;
using UnityEngine;

public class DataAPIController : Singleton<DataAPIController>
{
    [SerializeField] DataBaseModel dataModel;
    public void InitData(Action<bool> callback)
    {
        dataModel.CreateData((isNew)=>{

            if (isNew)
            {
                callback(true);
            }
            else
            {
                callback(false);
            }
        });
    }

    #region Mission
    public int GetMap()
    {
        return dataModel.ReadData<int>(DataPath.CURRENTMAP);
    }

    public void AddMap()
    {
        int map = GetMap();
        map += 1;
        dataModel.UpdateData(DataPath.CURRENTMAP, map);
    }

    public int GetExperience()
    {
        return dataModel.ReadData<int>(DataPath.EXPERIENCE);
    }

    public void AddExperience(int experienceAdd)
    {
        int experience = GetExperience();
        experience += experienceAdd;
        dataModel.UpdateData(DataPath.EXPERIENCE, experience);
    }

    public void ResetExperience()
    {
        dataModel.UpdateData(DataPath.EXPERIENCE, 0);
    }

    public void OnLevelUp(int exp)
    {
        ConfigMissionRecord cf = ConfigManager.instance.configMission.GetMissionRecord(GetMap());
        int currentExp = GetExperience() + exp;
        if(currentExp >= cf.Experience)
        {
            AddMap();
            ResetExperience();
        }
        else
        {
            AddExperience(exp);
        }
    }

    #endregion

    #region Gold
    public int GetGold()
    {
        return dataModel.ReadData<int>(DataPath.GOLD);
    }
    public void AddGold(int goldAdd)
    {
        int gold = GetGold();
        gold += goldAdd;
        dataModel.UpdateData(DataPath.GOLD, gold);
    }
    public void PayGold(int goldPay)
    {
        int gold = GetGold();
        gold -= goldPay;
        dataModel.UpdateData(DataPath.GOLD, gold);
    }
    #endregion

    #region Ticket
    public int GetTicket()
    {
        return dataModel.ReadData<int>(DataPath.TICKET);
    }
    public void AddTicket(int ticketAdd)
    {
        int ticket = GetTicket();
        ticket += ticketAdd;
        dataModel.UpdateData(DataPath.TICKET, ticket);
    }
    public void PayTicket(int ticketPay)
    {
        int ticket = GetTicket();
        ticket -= ticketPay;
        dataModel.UpdateData(DataPath.TICKET, ticket);
    }
    #endregion

    #region Energy
    public int GetEnergy()
    {
        return dataModel.ReadData<int>(DataPath.ENERGY);
    }
    public void AddEnergy(int energyAdd)
    {
        int energy = GetEnergy();
        energy += energyAdd;
        dataModel.UpdateData(DataPath.ENERGY, energy);
    }
    public void PayEnergy(int energyPay)
    {
        int energy = GetEnergy();
        energy -= energyPay;
        dataModel.UpdateData(DataPath.ENERGY, energy);
    }
    #endregion

     #region Quest

    public Dictionary<string, ItemAchivementData> GetAllQuestProgress()
    {
        Dictionary<string, ItemAchivementData> dic = dataModel.ReadData<Dictionary<string, ItemAchivementData>>(DataPath.DIC_QUEST);
        if (dic == null || dic.Count == 0)
        {
            dic = new Dictionary<string, ItemAchivementData>();
            foreach (ConfigQuestRecord e in ConfigManager.instance.configQuest.GetAllQuestRecord())
            {
                ItemAchivementData data = new ItemAchivementData();
                data.idAchivement = e.ID;
                data.isCollect = false;
                dic.Add(e.ID.ToKey(), data);
            }
        }
        dataModel.UpdateData(DataPath.DIC_QUEST, dic);
        return dic;
    }

    public ItemAchivementData GetItemQuestProgress(int id)
    {
        Dictionary<string, ItemAchivementData> dic = dataModel.ReadData<Dictionary<string, ItemAchivementData>>(DataPath.DIC_QUEST);
        return dic[id.ToKey()];
    }

    public void OnCollectQuest(ConfigQuestRecord cf, Action<bool> callback)
    {
        ItemAchivementData itemQuest = GetItemQuestProgress(cf.ID);
        if (itemQuest.number >= cf.Number)
        {
            itemQuest.isCollect = true;
            dataModel.UpdateDictionary<ItemAchivementData>(DataPath.DIC_QUEST, cf.ID.ToKey(), itemQuest);
            foreach (ItemData e in cf.Reward)
            {
                //AddItemSupport(e);
            }
            //DataAPIController.instance.setDatabase();
            callback?.Invoke(true);
        }
        else
        {
            callback?.Invoke(false);
        }
    }

    public void OnUpdateQuest(ConfigQuestRecord cf, int number)
    {
        ItemAchivementData itemQuest = GetItemQuestProgress(cf.ID);
        itemQuest.number += number;
        dataModel.UpdateDictionary<ItemAchivementData>(DataPath.DIC_QUEST, cf.ID.ToKey(), itemQuest);
        //DatabaseController.instance.setDatabase();
    }

    #endregion

    #region Daily

    public void OnNoAds()
    {
        bool noAds = true;
        dataModel.UpdateData(DataPath.ADS, noAds);
    }

    #endregion
}