using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    private ConfigMissionRecord configMission;
    public int currentMap;
    public int mapLevel;
    public List<GameObject> mouseHole;
    public Transform mouseHidePlace;
    public List<CharacterControl> lsCharacterControl;
    public int mouseCount;
    public Text timerText;
    public Text mouseText;
    public float timeRemaining;
    private bool timerIsRunning;
    public List<GameObject> lsHole_Mask;

    [Header("Grid Settings")]
    public int gridWidth = 4; // Lưới 4x3
    // Tạo một đối tượng của lớp PatternGenerator
    private PatternGenerator patternGenerator;
    public bool starPlay;
    public bool isWait;

    void Start()
    {
        currentMap = DataAPIController.instance.GetMap();
        configMission = ConfigManager.instance.configMission.GetMissionRecord(currentMap);
        // Khởi tạo bộ tạo pattern khi game bắt đầu
        // Nó sẽ nhớ 10 pattern gần nhất
        patternGenerator = new PatternGenerator(10);
        timeRemaining = configMission.RoundTime * 10;
        // Bắt đầu bộ đếm ngay khi game chạy

        isWait = true;
        starPlay = false;
        StartCoroutine(starGame());
    }

    void Update()
    {

        if (starPlay)
        {

            if (lsCharacterControl.All(character => character.isDone == true))
            {
                foreach (var e in lsCharacterControl)
                {
                    e.isDone = false;
                }
                isWait = true;
                StartNewWave();
            }


                // --- XỬ LÝ TIMER CHÍNH CỦA GAME (giữ nguyên) ---
                if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else if (timerIsRunning) // Thêm điều kiện để chỉ chạy 1 lần
            {
                Debug.Log("Hết giờ!");
                timerIsRunning = false; // Dừng timer ngay lập tức
                if (mouseCount >= configMission.MoustTarget) // Sửa thành >= để bao gồm cả trường hợp bằng
                {
                    DialogMapViewParam dialogMapViewParam = new DialogMapViewParam();
                    dialogMapViewParam.configMission = configMission;
                    DialogManager.instance.ShowDialog(DialogIndex.DialogVictory, dialogMapViewParam);
                }
                else
                {
                    DialogManager.instance.ShowDialog(DialogIndex.DialogLose);
                }
            }
        }
    }

    private IEnumerator starGame()
    {
        yield return new WaitForSeconds(2f);
        OnCharacterSpawn();
        StartNewWave();
        timerIsRunning = true;
        starPlay = true;
    }

    void StartNewWave()
    {
        // === GỌI HÀM ĐỂ LẤY DANH SÁCH INDEX ===
        List<int> holeIndexes = patternGenerator.GenerateUniqueConnectedPattern(
            lsCharacterControl.Count,       // Số lượng chuột cần
            mouseHole.Count,     // Tổng số lỗ có sẵn
            gridWidth            // Chiều rộng của lưới
        );

        if (holeIndexes != null)
        {
            //Debug.Log("Đợt mới sẽ xuất hiện ở các vị trí: " + string.Join(", ", holeIndexes));

            // Bây giờ bạn có thể dùng list `holeIndexes` này để ra lệnh
            // cho các con chuột di chuyển đến các lỗ tương ứng.
            int i = 0;

            foreach (int index in holeIndexes)
            {
                //Debug.Log(index);
                lsCharacterControl[i].transform.SetParent(mouseHole[index].transform);
                lsCharacterControl[i].transform.localPosition = lsCharacterControl[i].startPosition;
                lsCharacterControl[i].holeIndexes = i;
                lsCharacterControl[i].OnDone();
                i++;
            }
        }
        else
        {
            Debug.LogWarning("Không thể tạo pattern mới.");
        }
    }

    public void OnCharacterSpawn()
    {
        foreach (var e in configMission.MouseNumberID)
        {
            ConfigCharacterRecord configCharacter = ConfigManager.instance.configCharacter.getCharacter(e);
            CharacterControl characterSpawn = Instantiate(Resources.Load("Prefabs/" + configCharacter.Prefab, typeof(CharacterControl))) as CharacterControl;

            // Sửa lại hàm Setup để truyền vào các tham số mới
            characterSpawn.Setup(configCharacter);
            characterSpawn._mouseHidePlace = mouseHidePlace;
            characterSpawn.gameManager = this;
            characterSpawn.transform.SetParent(mouseHidePlace.transform);
            characterSpawn.transform.localPosition = Vector3.zero;
            lsCharacterControl.Add(characterSpawn);
        }
    }

    // Bạn cần có thêm hàm AddScore ở đây để CharacterA1_Control có thể gọi
    public void AddScore(int amount)
    {
        mouseCount += amount;
        
        mouseText.text = mouseCount.ToString("D4");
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
}