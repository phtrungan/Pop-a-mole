using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Một lớp chuyên dụng để tạo ra các "pattern" (khuôn mẫu) ngẫu nhiên.
/// Pattern là một danh sách các index liền kề nhau trên một lưới ảo.
/// Lớp này đảm bảo các pattern không bị trùng lặp trong một số lần gọi gần nhất.
/// </summary>
public class PatternGenerator
{
    // Biến lưu trữ lịch sử các pattern đã tạo ra
    private Queue<HashSet<int>> patternHistory = new Queue<HashSet<int>>();
    private int historySize;

    /// <summary>
    /// Hàm khởi tạo, yêu cầu kích thước lịch sử cần lưu.
    /// </summary>
    /// <param name="historySizeToKeep">Số lượng pattern gần nhất cần ghi nhớ để không lặp lại.</param>
    public PatternGenerator(int historySizeToKeep = 10)
    {
        this.historySize = historySizeToKeep;
    }

    /// <summary>
    /// Hàm chính để tạo ra một danh sách các index ngẫu nhiên, liền kề và duy nhất.
    /// </summary>
    /// <param name="count">Số lượng phần tử mong muốn trong danh sách (ví dụ: 3 con chuột).</param>
    /// <param name="totalElements">Tổng số phần tử trong không gian (ví dụ: 12 lỗ chuột).</param>
    /// <param name="gridWidth">Chiều rộng của lưới (ví dụ: 4 cho lưới 4x3).</param>
    /// <returns>Một List<int> chứa các index đã được chọn, hoặc null nếu không thể tạo.</returns>
    public List<int> GenerateUniqueConnectedPattern(int count, int totalElements, int gridWidth)
    {
        if (count > totalElements || count <= 0)
        {
            Debug.LogError("Số lượng phần tử yêu cầu không hợp lệ!");
            return null;
        }

        HashSet<int> finalPattern = null;
        int maxAttempts = 50; // Giới hạn số lần thử để tránh vòng lặp vô tận

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            HashSet<int> candidatePattern = CreateConnectedCluster(count, totalElements, gridWidth);

            // Nếu không tạo được cụm đủ lớn, thử lại
            if (candidatePattern == null || candidatePattern.Count < count) continue;

            // So sánh pattern ứng cử viên với lịch sử
            bool isDuplicate = patternHistory.Any(oldPattern => oldPattern.SetEquals(candidatePattern));

            // Nếu không trùng lặp, đây là pattern chúng ta cần
            if (!isDuplicate)
            {
                finalPattern = candidatePattern;
                break;
            }
        }

        // Nếu sau nhiều lần thử vẫn không ra pattern mới, chấp nhận pattern cuối cùng
        if (finalPattern == null)
        {
            finalPattern = CreateConnectedCluster(count, totalElements, gridWidth);
        }

        // Cập nhật lịch sử
        if (finalPattern != null)
        {
            patternHistory.Enqueue(finalPattern);
            if (patternHistory.Count > historySize)
            {
                patternHistory.Dequeue();
            }
            return finalPattern.ToList();
        }

        return null;
    }

    /// <summary>
    /// Tạo ra một cụm các index liền kề nhau.
    /// </summary>
    private HashSet<int> CreateConnectedCluster(int count, int totalElements, int gridWidth)
    {
        var cluster = new HashSet<int>();
        var frontier = new List<int>();

        int startIndex = Random.Range(0, totalElements);
        cluster.Add(startIndex);
        frontier.AddRange(GetNeighbors(startIndex, totalElements, gridWidth));

        while (cluster.Count < count && frontier.Count > 0)
        {
            int nextIndex = frontier[Random.Range(0, frontier.Count)];
            frontier.Remove(nextIndex);

            if (!cluster.Contains(nextIndex))
            {
                cluster.Add(nextIndex);
                foreach (var neighbor in GetNeighbors(nextIndex, totalElements, gridWidth))
                {
                    if (!cluster.Contains(neighbor) && !frontier.Contains(neighbor))
                    {
                        frontier.Add(neighbor);
                    }
                }
            }
        }
        return cluster;
    }

    /// <summary>
    /// Lấy danh sách các index hàng xóm của một index cho trước.
    /// </summary>
    private List<int> GetNeighbors(int index, int totalElements, int gridWidth)
    {
        var neighbors = new List<int>();
        int x = index % gridWidth;

        // Trái
        if (x > 0) neighbors.Add(index - 1);
        // Phải
        if (x < gridWidth - 1) neighbors.Add(index + 1);
        // Trên
        if (index - gridWidth >= 0) neighbors.Add(index - gridWidth);
        // Dưới
        if (index + gridWidth < totalElements) neighbors.Add(index + gridWidth);

        return neighbors;
    }
}