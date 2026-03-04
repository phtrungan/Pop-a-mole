using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BubbleController : MonoBehaviour
{
    // === CÁC BIẾN ĐỂ TINH CHỈNH TRONG UNITY EDITOR ===
    [Header("UI Elements")]
    public RectTransform mouseRectTransform; // Kéo object UI Image của con chuột vào đây

    [Header("Movement Settings")]
    public float moveSpeed = 10f; // Tốc độ cho UI thường cần giá trị lớn hơn
    public float peakPauseDuration = 1f; // Thời gian chuột dừng ở trên đỉnh

    //[Header("Scoring")]
    //public int peakScore = 20; // Điểm khi đập trúng lúc chuột ở trên đỉnh
    //public int normalScore = 5; // Điểm khi đập lúc chuột đang di chuyển

    public Sprite standSprite;
    public Sprite stunnedSprite;
    public Image mouseImage;

    // === TRẠNG THÁI CỦA CHUỘT ===
    public enum MouseState { Hidden, Rising, AtPeak, Falling, Hit }
    private MouseState currentState;

    // Thêm dòng này để cho phép GameManager đọc trạng thái một cách an toàn
    public MouseState CurrentState { get { return currentState; } }


    // === VỊ TRÍ ===
    private Vector2 startPosition; // Dùng Vector2 cho UI
    private Vector2 peakPosition;

    public GameManager gameManager;

    void Awake()
    {
        peakPauseDuration = 2f;

        mouseImage.sprite = standSprite;
        // 1. Gán trực tiếp vị trí ban đầu bạn muốn
        startPosition = new Vector2(0, -190f);

        // 2. Quan trọng: Cập nhật ngay lập tức vị trí của UI Image trên màn hình
        mouseRectTransform.anchoredPosition = startPosition;

        // Các dòng code còn lại giữ nguyên, chúng sẽ tự động tính toán vị trí peak dựa trên startPosition mới
        float imageHeight = mouseRectTransform.rect.height;
        peakPosition = startPosition + new Vector2(0, imageHeight);
        currentState = MouseState.Hidden;
    }

    // === HÀM CHÍNH ĐỂ KÍCH HOẠT CHUỘT ===
    public void Show()
    {
        if (currentState == MouseState.Hidden)
        {
            StartCoroutine(AnimateMouse());
        }
    }

    // Coroutine điều khiển hoạt ảnh của con chuột
    private IEnumerator AnimateMouse()
    {
        currentState = MouseState.Rising;

        while (Vector2.Distance(mouseRectTransform.anchoredPosition, peakPosition) > 0.1f)
        {           
            mouseRectTransform.anchoredPosition = Vector2.MoveTowards(mouseRectTransform.anchoredPosition, peakPosition, moveSpeed * Time.deltaTime +5);
            yield return null;
        }
        mouseRectTransform.anchoredPosition = peakPosition;

        currentState = MouseState.AtPeak;
        yield return new WaitForSeconds(peakPauseDuration);

        currentState = MouseState.Falling;
        while (Vector2.Distance(mouseRectTransform.anchoredPosition, startPosition) > 0.1f)
        {
            mouseRectTransform.anchoredPosition = Vector2.MoveTowards(mouseRectTransform.anchoredPosition, startPosition, moveSpeed * Time.deltaTime +2);
            yield return null;
        }
        mouseRectTransform.anchoredPosition = startPosition;

        currentState = MouseState.Hidden;
    }

    // === HÀM XỬ LÝ CLICK MỚI ===
    // Hàm này phải là public để Button có thể gọi được.
    // Chúng ta sẽ không dùng OnMouseDown nữa.
    public void OnMouseClick()
    {
        // Nếu chuột đang ẩn hoặc đã bị đập rồi thì không làm gì cả.
        // Điều này đảm bảo code bên dưới chỉ chạy MỘT LẦN cho mỗi lần chuột xuất hiện.
        if (currentState == MouseState.Hidden || currentState == MouseState.Hit)
        {
            return;
        }

        //int scoreToAward = (currentState == MouseState.AtPeak) ? peakScore : normalScore;

        // === VỊ TRÍ THÊM ĐIỂM LÝ TƯỞNG ===
        // Gọi hàm cộng điểm ngay tại đây.
        // Vì câu lệnh return ở trên, dòng này sẽ không bao giờ được gọi 2 lần liên tiếp.
        if (gameManager != null)
        {
           // gameManager.AddMouseScoure(1);
        }
        else
        {
            Debug.LogError("Chưa gán GameManager cho BubbleController!");
        }

        // Sau khi cộng điểm, mới tiến hành các hiệu ứng bị đập
        Hit();
    }

    private void Hit()
    {
        currentState = MouseState.Hit;
        mouseImage.sprite = stunnedSprite;
        StopAllCoroutines();
        StartCoroutine(QuickHide());

    }

    private IEnumerator QuickHide()
    {
        while (Vector2.Distance(mouseRectTransform.anchoredPosition, startPosition) > 0.1f)
        {
            mouseRectTransform.anchoredPosition = Vector2.MoveTowards(mouseRectTransform.anchoredPosition, startPosition , moveSpeed * Time.deltaTime + 2f);
            yield return null;
        }
        // Đặt vị trí cuối cùng để đảm bảo chính xác
        mouseRectTransform.anchoredPosition = startPosition;

        // === Đây là vị trí bạn cần thêm code ===
        // Sau khi vòng lặp kết thúc, đổi sprite của con chuột
        if (mouseImage != null && standSprite != null)
        {
            mouseImage.sprite = standSprite;
        }

        currentState = MouseState.Hidden;
    }
}
