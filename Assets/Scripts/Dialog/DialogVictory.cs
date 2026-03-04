using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogVictory : MainDialog
{
    public Text title;
    public Image expProgress;
    public Text expTextProgress;
    public ConfigMissionRecord cf;

    // === CÁC BIẾN CẤU HÌNH ===
    // Bạn có thể chỉnh các giá trị này trong Inspector
    public float gainedExperience;
    public float maxExperience;
    public float totalExperience;

    [Header("Animation Settings")]
    public float animDuration = 1.5f; // Thời gian chạy hiệu ứng (1.5 giây)

    // === BIẾN ĐỂ CHẠY ANIM TRONG UPDATE ===
    private bool isAnimatingExp = false;
    private float animStartTime;
    private float animStartPercent;
    private float animEndPercent;

    public Text goldRewardText;
    public Text ticketRewardText;
    public Image goldReward;
    public Image ticketReward;

    public override void Setup(DialogParam param)
    {
        DialogMapViewParam dialogMapViewParam = (DialogMapViewParam)param;
        cf = dialogMapViewParam.configMission;

        //float lastPercent = DataAPIController.instance.GetExperience() / cf.ExpReward;
        float currentPercent = DataAPIController.instance.GetExperience() / cf.Experience;

        expTextProgress.text = currentPercent.ToString() + " %";
        expProgress.rectTransform.sizeDelta = new Vector2(400 * currentPercent, 57);

        // 1. LẤY DỮ LIỆU THẬT CỦA BẠN
        gainedExperience = cf.ExpReward;
        maxExperience = cf.Experience;
        totalExperience = DataAPIController.instance.GetExperience() + gainedExperience;

        // 2. TÍNH TOÁN % BẮT ĐẦU VÀ KẾT THÚC
        animStartPercent = Mathf.Clamp01(currentPercent / maxExperience);
        animEndPercent = Mathf.Clamp01(totalExperience / maxExperience);

        // 3. THIẾT LẬP ĐỂ BẮT ĐẦU HIỆU ỨNG
        animStartTime = Time.time;
        isAnimatingExp = true; // Bật "cờ" để Update bắt đầu chạy

        title.text = "";
        goldReward.gameObject.SetActive(false);
        ticketReward.gameObject.SetActive(false);
    }

    public void OnBackToBase()
    {
        LoadSceneManager.instance.LoadSceneByName("Buffer", () =>
        {            
            ViewManager.instance.OnSwitchView(ViewIndex.MapView);
        });
        DialogManager.instance.HideDialog(this.dialogIndex, null);
        
    }

    private void Update()
    {
        Time.timeScale = 1;
        // Kiểm tra xem cờ hiệu ứng có đang bật không
        if (isAnimatingExp)
        {
            
            // 1. Tính toán thời gian đã trôi qua
            float elapsedTime = Time.time - animStartTime;
   ;

            // 2. Tính toán tỷ lệ hoàn thành (một số từ 0.0 đến 1.0)
            float t = Mathf.Clamp01(elapsedTime / animDuration);

            // 3. Dùng Lerp để tìm % và chiều rộng hiện tại
            float currentPercent = Mathf.Lerp(animStartPercent, animEndPercent, t);
            float currentWidth = 400 * currentPercent; // Giả sử chiều rộng tối đa là 400

            // 4. Cập nhật UI
            expProgress.rectTransform.sizeDelta = new Vector2(currentWidth, 57);
            expTextProgress.text = (currentPercent * 100).ToString("F0") + " %";

            // 5. Nếu hiệu ứng hoàn thành (t >= 1), dừng lại
            if (t >= 1.0f)
            {
                isAnimatingExp = false; // Tắt cờ, Update sẽ không chạy code này nữa
                if(totalExperience >= maxExperience)
                {
                    title.text = "State clear!";
                    DataAPIController.instance.AddMap();
                    goldReward.gameObject.SetActive(true);
                    goldRewardText.text = cf.GoldReward.ToString();
                }
                else
                {
                    title.text = "Well done!";
                    DataAPIController.instance.AddExperience(cf.ExpReward);
                    goldReward.gameObject.SetActive(true);
                    goldRewardText.text = cf.GoldReward.ToString();
                }
            }
        }
    }
}
