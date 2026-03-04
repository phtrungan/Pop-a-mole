using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestRewardItem : MonoBehaviour
{
    public Image avatar;
    public Text titleText;
    public Text detailText;
    public Button claimBtn;
    public Text progressText;

    public void Setup(ConfigQuestRecord cf, ItemAchivementData itemAchivement)
    {
        titleText.text = cf.Name.ToString();
        detailText.text = cf.Description.ToString();
        claimBtn.gameObject.SetActive(true);
        progressText.text = cf.Number.ToString();
    }

}
