using System.Collections.Generic;
using UnityEngine;

public class QuestView : MainView
{
    public Transform parenItem;
    public QuestRewardItem achievementRewardItem;
    public List<QuestRewardItem> lsAchievementRewards = new List<QuestRewardItem>();

    public override void Setup(ViewParam param)
    {
        
        Dictionary<string, ItemAchivementData> dicAchivement = DataAPIController.instance.GetAllQuestProgress();

        if (lsAchievementRewards.Count == 0)
        {            
            foreach(ConfigQuestRecord e in ConfigManager.instance.configQuest.GetAllRecord())
            {
                QuestRewardItem item = Instantiate(achievementRewardItem);
                ItemAchivementData itemAchivement = null;
                dicAchivement.TryGetValue(e.ID.ToKey(), out itemAchivement);
                item.Setup(e, itemAchivement);
                lsAchievementRewards.Add(item);
                item.gameObject.transform.SetParent(parenItem, false);
            }
        }
        else
        {
            int i = 0;
            foreach (ConfigQuestRecord e in ConfigManager.instance.configQuest.GetAllRecord())
            {
                ItemAchivementData itemAchivement = null;
                dicAchivement.TryGetValue(e.ID.ToKey(), out itemAchivement);
                lsAchievementRewards[i].Setup(e, itemAchivement);
                i++;
            }
        }
    }
}
