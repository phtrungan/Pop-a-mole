using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEvent246Manager : Singleton<GameEvent246Manager>
{
    public List<GameObject> mouseHole;
    public CharacterControl fakeRabitSpawn;
    public List<CharacterControl> lsRabit;
    public CharacterControl rabitSpawn;
    public GameObject mouseHidePlace;
    public ConfigCharacterRecord configFakeRabit;
    public ConfigCharacterRecord configRabit;
    public int rabbitCount;
    private bool starPlay;
    public int totalWave;
    public Text turnText;
    public Text rabbitText;

    [Header("Cấu hình Độ khó")]
    public float startStayTime = 1f; // Thời gian hiện ban đầu (2 giây)
    public float minStayTime = 3.5f;   // Thời gian hiện nhanh nhất có thể (0.5 giây)
    [Range(0.8f, 0.99f)]
    public float difficultyMultiplier = 0.85f; // Mỗi màn thời gian sẽ còn 95% so với màn trước
    private float currentStayTime; // Biến dùng thực tế trong game

    // Start is called before the first frame update
    void Start()
    {
        totalWave = 20;
        turnText.text = totalWave.ToString();
        configFakeRabit = ConfigManager.instance.configCharacter.getCharacter(3);
        configRabit = ConfigManager.instance.configCharacter.getCharacter(4);
        starPlay = false;
        currentStayTime = startStayTime;
        OnCharacterSpawn();
        StartCoroutine(starGame());
    }

    // Update is called once per frame
    void Update()
    {
        if (starPlay)
        {
            if (totalWave == 0)
            {
                DialogManager.instance.ShowDialog(DialogIndex.DialogComplete);
            }
            else
            {
                if (lsRabit.All(character => character.isDone == true))
                {
                    foreach (var e in lsRabit)
                    {
                        e.isDone = false;
                        e.moveSpeed *= 1.1f;
                        e.peakTime = GetCurrentStayTime();
                    }
                    Debug.Log(GetCurrentStayTime());
                    totalWave--;
                    turnText.text = totalWave.ToString();
                    StartNewWave();
                }
            }
        }
    }

    private IEnumerator starGame()
    {
        yield return new WaitForSeconds(3f);
        StartNewWave();
        starPlay = true;
    }

    void StartNewWave()
    {
        // 1. Lấy vị trí ngẫu nhiên
        int randomPosition = AdvancedNonRepeatingRandom.instance.GetNextNumber(0, 9);

        // 2. Tạo biến đếm riêng cho danh sách thỏ thường (bắt đầu từ 1 vì 0 là thỏ đặc biệt)
        int currentRabbitIndex = 1;

        CalculateNextDifficulty();

        // 3. Duyệt qua tất cả các hố
        for (int i = 0; i < mouseHole.Count; i++)
        {
            if (i == randomPosition)
            {
                // === NẾU LÀ HỐ MAY MẮN ===
                // Đặt con thỏ ĐẦU TIÊN (index 0) vào hố này
                lsRabit[0].transform.SetParent(mouseHole[i].transform);

                // Reset vị trí về 0 để nó nằm ngay ngắn trong hố (quan trọng)
                lsRabit[0].transform.localPosition = lsRabit[0].startPosition;
                
                lsRabit[0].OnDone(); // Gọi hàm khởi tạo cho thỏ 0
            }
            else
            {
                // === NẾU LÀ HỐ THƯỜNG ===
                // Đặt con thỏ TIẾP THEO vào (dùng biến đếm currentRabbitIndex)
                lsRabit[currentRabbitIndex].transform.SetParent(mouseHole[i].transform);

                // Reset vị trí
                lsRabit[currentRabbitIndex].transform.localPosition = lsRabit[currentRabbitIndex].startPosition;

                lsRabit[currentRabbitIndex].OnDone();

                // Tăng biến đếm lên để lần sau lấy con thỏ kế tiếp
                currentRabbitIndex++;
            }
        }
    }
    public void OnCharacterSpawn()
    {
        int randomPosition = Random.Range(0, 9);

        for(int i = 0; i< mouseHole.Count; i++)
        {
            if(i == 0)
            {
                rabitSpawn = Instantiate(Resources.Load("Prefabs/" + configRabit.Prefab, typeof(CharacterControl))) as CharacterControl;
                rabitSpawn.gameObject.transform.SetParent(mouseHidePlace.transform);
                rabitSpawn.Setup(configRabit);
                //rabitSpawn.moveSpeed = 30f;
                lsRabit.Add(rabitSpawn);
            }
            else
            {
                fakeRabitSpawn = Instantiate(Resources.Load("Prefabs/" + configFakeRabit.Prefab, typeof(CharacterControl))) as CharacterControl;
                fakeRabitSpawn.gameObject.transform.SetParent(mouseHidePlace.transform);
                fakeRabitSpawn.Setup(configFakeRabit);
                //fakeRabitSpawn.moveSpeed = 30f;
                lsRabit.Add(fakeRabitSpawn);
            }
        }
    }

    public void AddScore(int amount)
    {
        rabbitCount += amount;

        rabbitText.text = rabbitCount.ToString("D2");
    }

    void CalculateNextDifficulty()
    {
        // Thuật toán: Nhân với tỷ lệ giảm dần
        currentStayTime = Mathf.Max(currentStayTime * difficultyMultiplier, minStayTime);
    }

    // Hàm getter để các con thỏ lấy thời gian này
    public float GetCurrentStayTime()
    {
        return currentStayTime;
    }
}
