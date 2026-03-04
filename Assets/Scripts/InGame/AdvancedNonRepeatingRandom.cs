using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdvancedNonRepeatingRandom : MonoBehaviour
{
    // Sử dụng List để lưu lại các số gần đây.
    // List linh hoạt hơn mảng trong trường hợp này.
    public List<int> recentNumbers = new List<int>();

    [Tooltip("Số lượng kết quả gần nhất mà ta không muốn lặp lại.")]
    public int historySize = 4; // 4 là gần 50% của dãy 9 số (0-8)

    // Biến instance static để truy cập từ bên ngoài
    public static AdvancedNonRepeatingRandom instance;

    private void Awake()
    {
        // === QUAN TRỌNG: PHẢI CÓ ĐOẠN NÀY ===
        if (instance == null)
        {
            instance = this; // Gán chính nó vào biến instance
        }
        else
        {
            Destroy(gameObject); // Nếu đã có 1 cái rồi thì hủy cái mới đi để tránh trùng lặp
        }
        // =====================================
    }

    /// <summary>
    /// Lấy một số ngẫu nhiên từ min (bao gồm) đến max (không bao gồm)
    /// đảm bảo không trùng với các số trong lịch sử gần đây.
    /// </summary>
    public int GetNextNumber(int min, int max)
    {
        // Kiểm tra để tránh vòng lặp vô tận nếu historySize quá lớn
        if (historySize >= (max - min))
        {
            Debug.LogError("Lỗi: History Size không được lớn hơn hoặc bằng dãy số!");
            return -1;
        }

        int nextNumber;
        do
        {
            nextNumber = Random.Range(min, max);
        }
        while (recentNumbers.Contains(nextNumber)); // Kiểm tra nếu số mới đã có trong list

        // Thêm số mới vào lịch sử
        recentNumbers.Add(nextNumber);

        // Nếu lịch sử quá dài, xóa đi số cũ nhất (ở đầu danh sách)
        if (recentNumbers.Count > historySize)
        {
            recentNumbers.RemoveAt(0);
        }

        return nextNumber;
    }

}
