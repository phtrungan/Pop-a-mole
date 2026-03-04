using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapManager : Singleton<MapManager>
{
    private ConfigMissionRecord configMission;
    public int currentMap;
    public int mapLevel;
    public Text timerText;
    public float timeRemaining; // Thời gian bắt đầu đếm ngược (giây)
    private bool timerIsRunning = false;
    public List<BubbleController> bubbles; // Danh sách tất cả các bong bóng

    [Header("Game Loop Settings")] // Thêm Header để dễ quản lý
    public float minSpawnDelay = 1.5f; // Thời gian chờ tối thiểu (giây)
    public float maxSpawnDelay = 2.5f; // Thời gian chờ tối đa (giây)
    private float timeCount;
    private float randomDelay;

    // Kéo GameObject RandomGenerator vào ô này trong Inspector
    public AdvancedNonRepeatingRandom randomGenerator;

    private bool isEndGame;
    //private bool isWaveActive = false; // <-- THÊM BIẾN TRẠNG THÁI NÀY

    // Start is called before the first frame update
    void Start()
    {
        timeCount = 0;
        // Bắt đầu bộ đếm ngay khi game chạy
        timerIsRunning = true;
        currentMap = DataAPIController.instance.GetMap();
        configMission = ConfigManager.instance.configMission.GetMissionRecord(currentMap);
        timeRemaining = configMission.RoundTime * 2;
        isEndGame = false;

        // Tính toán một khoảng thời gian chờ ngẫu nhiên
        randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
    }

    // Update is called once per frame
    void Update()
    {
        if(isEndGame == false)
        {
            timeCount += Time.deltaTime;
            if (timeCount >= randomDelay)
            {
                timeCount = 0;
                ShowRandomBubble();
                randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
            }
        }

        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                // Trừ đi thời gian đã trôi qua kể từ frame trước
                timeRemaining -= Time.deltaTime;
                
                DisplayTime(timeRemaining);
            }
            else
            {
                Debug.Log("Hết giờ!");
                isEndGame = true;
                timeRemaining = 0;
                timerIsRunning = false;
                // Ở đây, bạn có thể gọi hàm kết thúc game
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        // Xử lý để thời gian không hiển thị số âm
        timeToDisplay = Mathf.Max(0, timeToDisplay);

        // Tính toán phút và giây
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        // Định dạng chuỗi để hiển thị dưới dạng "00:00"
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

   // Hàm chọn ngẫu nhiên một bong bóng và cho nó phồng lên
    void ShowRandomBubble()
    {
        //int randomIndex = Random.Range(0, bubbles.Count);
        int randomIndex = randomGenerator.GetNextNumber(0, bubbles.Count);

        // Chỉ cần gọi hàm Show() là đủ, mọi thứ còn lại BubbleController sẽ tự lo
        bubbles[randomIndex].Show();
    }
}
