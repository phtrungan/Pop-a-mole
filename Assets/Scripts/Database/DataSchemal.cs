using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class PlayerData
{
    [SerializeField]
    public int tutorialStep;
    [SerializeField]
    public PlayerInfo playerInfo;
    [SerializeField]
    public AchivementData achivementData;
}

[Serializable]
public class PlayerInfo
{
    public string playerName;
    public int level;
    public int experience;
    public int gold;
    public int energy;
    public int ticket;
    public int currentMap;
    public bool isAds;
}

[Serializable]
public class AchivementData
{
    [SerializeField]
    public Dictionary<string, ItemAchivementData> dicQuest = new Dictionary<string, ItemAchivementData>();
}

[Serializable]
public class ItemAchivementData
{
    public int idAchivement;
    public int number;
    public bool isCollect;
}

[Serializable]
public class ItemData
{
    public int idItem;
    public int number;
}

public class DataPath
{
    public static string DATAKEY = "DATA";
    public static string PLAYERINFO = "playerInfo";
    public static string PLAYERNAME = "playerInfo/playerName";
    public static string EXPERIENCE = "playerInfo/experience";
    public static string GOLD = "playerInfo/gold";
    public static string ADS = "playerInfo/isAds";
    public static string ENERGY = "playerInfo/energy";
    public static string TICKET = "playerInfo/ticket";
    public static string CURRENTMAP = "playerInfo/currentMap";
    public static string TUTORIAL_STEP = "tutorialStep";
    public static string QUESTDATA = "questData";
    public static string DIC_QUEST = "achivementData/dicQuest";
    public static string DIC_ACHIVEMENT = "achivementData/dicArchivement";
}

