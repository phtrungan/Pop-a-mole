using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LoadingView : MainView
{
    //public Text tipLB;
    //public Text progressLB;
    public Image progressImage;
    public override void Setup(ViewParam param)
    {
        //ConfigTipRecord cf = ConfigManager.instance.configTip.GetRandom();
        //tipLB.text = "\""+cf.Desciption+"\"";
        //progressImage.fillAmount = 0;
        //progressLB.text = "0%";
        progressImage.rectTransform.sizeDelta = new Vector2(15, 23);


    }
    public void UpdateProgress(float val)
    {
        val = Mathf.Clamp(val, 0, 1f);
        //progressLB.text = Mathf.RoundToInt(val * 100f).ToString()+"%";
        //progressImage.fillAmount = val;
        progressImage.rectTransform.sizeDelta = new Vector2(516 * val, 23);
    }
}
