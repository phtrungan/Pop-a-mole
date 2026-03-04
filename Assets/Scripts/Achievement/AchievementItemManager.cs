using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementItemManager : MonoBehaviour
{
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForSeconds(3f);
        Dictionary<string, ItemAchivementData> dicQuest = DataAPIController.instance.GetAllQuestProgress();
        foreach (ConfigQuestRecord e in ConfigManager.instance.configQuest.GetAllRecord())
        {
            ItemAchivementData data;

            if (dicQuest.TryGetValue(e.ID.ToKey(), out data))
            {
                if (data.isCollect == false)
                {
                    CreateQuest(e);
                }
            }
            else
            {
                CreateQuest(e);
            }
        }
    }
    private void CreateQuest(ConfigQuestRecord cf)
    {
        GameObject item_Object = Instantiate(Resources.Load("Achievement/Quest/" + "QuestItemLog_" + cf.ID.ToString(), typeof(GameObject))) as GameObject;
        QuestItemLog item = item_Object.GetComponent<QuestItemLog>();
        item.transform.SetParent(transform);
        item.Setup(cf);
    }


}
