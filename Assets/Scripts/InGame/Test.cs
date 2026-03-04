//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using UnityEngine.UI;

//public class GameManager : MonoBehaviour
//{
//    private ConfigMissionRecord configMission;
//    public int currentMap;
//    public int mapLevel;
//    public List<GameObject> mouseHole;
//    public GameObject mouseHidePlace;
//    public List<CharacterControl> lsCharacterControl;
//    public int mouseCount;
//    public Text timerText;
//    public Text mouseText;
//    public float timeRemaining; // Thời gian bắt đầu đếm ngược (giây)


//    private bool timerIsRunning = false;
//    public List<BubbleController> bubbles; // Danh sách tất cả các bong bóng
//    [Header("Grid Settings")]
//    public int gridWidth = 4; // Ví dụ: Lưới 3x3 cho 9 hang chuột


//    [Header("Game Loop Settings")] // Thêm Header để dễ quản lý
//    public float minSpawnDelay; // Thời gian chờ tối thiểu (giây)
//    public float maxSpawnDelay; // Thời gian chờ tối đa (giây)
//    private float timeCount;
//    private float randomDelay;

//    //private bool isEndGame;
//    private bool isWaveActive = false; // <-- THÊM BIẾN TRẠNG THÁI NÀY

//    private Queue<HashSet<int>> patternHistory = new Queue<HashSet<int>>();
//    private const int PATTERN_HISTORY_SIZE = 10; // Giới hạn lịch sử là 10 bước

//    void Start()
//    {
//        currentMap = DataAPIController.instance.GetMap();
//        mapLevel = DataAPIController.instance.GetMapLevel();
//        configMission = ConfigManager.instance.configMission.GetMissionRecord(currentMap, mapLevel);
//        OnCharacterSpawn();

//        minSpawnDelay = .75f; // Thời gian chờ tối thiểu (giây)
//        maxSpawnDelay = 1f; // Thời gian chờ tối đa (giây)
//        timeCount = 0;
//        mouseCount = 0;
//        // Bắt đầu bộ đếm ngay khi game chạy
//        timerIsRunning = true;

//        timeRemaining = configMission.RoundTime * 10;
//        //isEndGame = false;
//        mouseText.text = "0/" + configMission.MoustTarget;

//        // Tính toán một khoảng thời gian chờ ngẫu nhiên
//        randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);

//    }

//    void Update()
//    {
//        // Nếu game chưa kết thúc
//        if (timerIsRunning)
//        {
//            // --- LUỒNG 1: CHỜ ĐỂ SPAWN ĐỢT MỚI ---
//            if (!isWaveActive)
//            {
//                timeCount += Time.deltaTime;
//                if (timeCount >= randomDelay)
//                {
//                    timeCount = 0;

//                    ShowRandomCharacter(configMission.MouseNumberID.Count);

//                    // Đánh dấu là đợt chuột đang hoạt động
//                    isWaveActive = true;

//                    // Reset lại thời gian chờ cho đợt tiếp theo
//                    randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
//                }
//            }
//            // --- LUỒNG 2: KIỂM TRA KHI NÀO ĐỢT CHUỘT KẾT THÚC ---
//            else
//            {
//                // Nếu tất cả chuột đã trốn đi
//                if (AreAllBubblesHidden())
//                {
//                    // Đánh dấu là đợt chuột đã kết thúc, quay lại trạng thái chờ
//                    isWaveActive = false;
//                }
//            }
//        }

//        // --- XỬ LÝ TIMER CHÍNH CỦA GAME (giữ nguyên) ---
//        if (timeRemaining > 0)
//        {
//            timeRemaining -= Time.deltaTime;
//            DisplayTime(timeRemaining);
//        }
//        else if (timerIsRunning) // Thêm điều kiện để chỉ chạy 1 lần
//        {
//            Debug.Log("Hết giờ!");
//            timerIsRunning = false; // Dừng timer ngay lập tức
//            if (mouseCount >= configMission.MoustTarget) // Sửa thành >= để bao gồm cả trường hợp bằng
//            {
//                DialogManager.instance.ShowDialog(DialogIndex.DialogVictory);
//            }
//            else
//            {
//                DialogManager.instance.ShowDialog(DialogIndex.DialogLose);
//            }
//        }
//    }

//    void DisplayTime(float timeToDisplay)
//    {
//        // Xử lý để thời gian không hiển thị số âm
//        timeToDisplay = Mathf.Max(0, timeToDisplay);

//        // Tính toán phút và giây
//        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
//        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

//        // Định dạng chuỗi để hiển thị dưới dạng "00:00"
//        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
//    }

//    public void ShowRandomCharacter(int totalCharToSpawn)
//    {
//        if (totalCharToSpawn > lsCharacterControl.Count)
//        {
//            totalCharToSpawn = lsCharacterControl.Count;
//        }
//        if (totalCharToSpawn <= 0) return;

//        HashSet<int> finalPattern = null;
//        int maxAttempts = 50;

//        for (int attempt = 0; attempt < maxAttempts; attempt++)
//        {
//            // --- Bước 1: Tạo pattern ứng cử viên LIỀN KỀ ---
//            HashSet<int> candidatePattern = new HashSet<int>();
//            List<int> frontier = new List<int>(); // "Vùng biên" các ô liền kề có thể mở rộng

//            // Chọn ngẫu nhiên một điểm bắt đầu
//            int startIndex = Random.Range(0, lsCharacterControl.Count);
//            candidatePattern.Add(startIndex);
//            frontier.AddRange(GetNeighbors(startIndex));

//            // Mở rộng cụm cho đến khi đủ số lượng
//            while (candidatePattern.Count < totalCharToSpawn && frontier.Count > 0)
//            {
//                // Chọn ngẫu nhiên một ô từ vùng biên để mở rộng
//                int nextIndex = frontier[Random.Range(0, frontier.Count)];
//                frontier.Remove(nextIndex); // Xóa khỏi vùng biên

//                if (!candidatePattern.Contains(nextIndex))
//                {
//                    candidatePattern.Add(nextIndex); // Thêm vào cụm
//                    // Thêm các hàng xóm mới của ô vừa thêm vào vùng biên
//                    List<int> newNeighbors = GetNeighbors(nextIndex);
//                    foreach (var neighbor in newNeighbors)
//                    {
//                        if (!candidatePattern.Contains(neighbor) && !frontier.Contains(neighbor))
//                        {
//                            frontier.Add(neighbor);
//                        }
//                    }
//                }
//            }

//            // Nếu không thể tạo đủ cụm (ví dụ: bị kẹt ở góc), thử lại
//            if (candidatePattern.Count < totalCharToSpawn) continue;

//            // --- Bước 2: So sánh pattern với lịch sử (giữ nguyên như cũ) ---
//            bool isDuplicate = patternHistory.Any(oldPattern => oldPattern.SetEquals(candidatePattern));

//            // --- Bước 3: Nếu không trùng lặp, chọn pattern này ---
//            if (!isDuplicate)
//            {
//                finalPattern = candidatePattern;
//                break;
//            }

//            if (attempt == maxAttempts - 1)
//            {
//                finalPattern = candidatePattern;
//            }
//        }

//        // --- Bước 4: Cập nhật lịch sử và hiển thị (giữ nguyên như cũ) ---
//        if (finalPattern != null)
//        {
//            patternHistory.Enqueue(finalPattern);
//            if (patternHistory.Count > PATTERN_HISTORY_SIZE)
//            {
//                patternHistory.Dequeue();
//            }

//            foreach (int index in finalPattern)
//            {
//                bubbles[index].Show();
//            }
//        }
//    }

//    public void AddMouseScoure(int mouseScoure)
//    {
//        mouseCount += mouseScoure;
//        mouseText.text = mouseCount + "/" + configMission.MoustTarget;
//    }

//    /// <summary>
//    /// Tìm và trả về danh sách các index liền kề (trên, dưới, trái, phải)
//    /// của một index cho trước trong một lưới.
//    /// </summary>
//    private List<int> GetNeighbors(int index)
//    {
//        List<int> neighbors = new List<int>();
//        int totalBubbles = bubbles.Count;

//        // Tọa độ x, y của index trên lưới
//        int x = index % gridWidth;
//        int y = index / gridWidth;

//        // Vị trí bên trái
//        if (x > 0) neighbors.Add(index - 1);
//        // Vị trí bên phải
//        if (x < gridWidth - 1) neighbors.Add(index + 1);
//        // Vị trí bên trên
//        if (index - gridWidth >= 0) neighbors.Add(index - gridWidth);
//        // Vị trí bên dưới
//        if (index + gridWidth < totalBubbles) neighbors.Add(index + gridWidth);

//        return neighbors;
//    }

//    /// <summary>
//    /// Kiểm tra xem tất cả các con chuột có đang ở trạng thái Ẩn (Hidden) hay không.
//    /// </summary>
//    /// <returns>True nếu tất cả đều đã ẩn, False nếu còn ít nhất 1 con đang hoạt động.</returns>
//    bool AreAllBubblesHidden()
//    {
//        // Duyệt qua tất cả các hang chuột
//        foreach (var bubble in bubbles)
//        {
//            // Sử dụng thuộc tính CurrentState ta vừa tạo
//            if (bubble.CurrentState != BubbleController.MouseState.Hidden)
//            {
//                // Tìm thấy một con chưa ẩn -> đợt chuột chưa kết thúc
//                return false;
//            }
//        }
//        // Nếu duyệt hết vòng lặp mà không có con nào đang hoạt động -> đợt chuột đã kết thúc
//        return true;
//    }


//    public void OnCharacterSpawn()
//    {
//        foreach (var e in configMission.MouseNumberID)
//        {

//            ConfigCharacterRecord configCharacter = ConfigManager.instance.configCharacter.getCharacter(e);
//            CharacterControl characterSpwan = Instantiate(Resources.Load("Prefabs/" + configCharacter.Prefab, typeof(CharacterControl))) as CharacterControl;
//            characterSpwan.Setup(configCharacter);
//            characterSpwan.gameObject.transform.SetParent(mouseHidePlace.transform);
//            lsCharacterControl.Add(characterSpwan);
//        }
//    }
//}
