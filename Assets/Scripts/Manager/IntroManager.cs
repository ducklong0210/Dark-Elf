using System.Collections;
using UnityEngine;
using TMPro; // Đảm bảo bạn đang dùng TextMeshPro

public class IntroManager : MonoBehaviour
{
    [Header("Kéo thả Text 1, 2, 3, 4 vào đây theo thứ tự")]
    public TextMeshPro[] introTexts; 

    [Header("Cấu hình tốc độ")]
    public float typingSpeed = 0.04f;       // Tốc độ xuất hiện từng ký tự (giây)
    public float delayBetweenTexts = 0.8f;  // Thời gian chờ sau khi chạy xong 1 câu để sang câu tiếp theo
    
    public GameObject menuButton;
    void Start()
    {
        // Bước 1: Ẩn toàn bộ 4 text đi khi vừa vào game
        foreach (TextMeshPro txt in introTexts)
        {
            if (txt != null)
            {
                txt.gameObject.SetActive(false);
            }
        }
        menuButton.SetActive(false);
        
        StartCoroutine(PlayIntroSequence());
    }

    IEnumerator PlayIntroSequence()
    {
        // Duyệt qua lần lượt từ Text 1 đến Text 4
        for (int i = 0; i < introTexts.Length; i++)
        {
            TextMeshPro currentText = introTexts[i];
            if (currentText == null) continue;

            // 1. Bật Object Text hiện tại lên
            currentText.gameObject.SetActive(true);

            // 2. Đặt số ký tự nhìn thấy ban đầu bằng 0 (ẩn chữ đi nhưng giữ nguyên format)
            currentText.maxVisibleCharacters = 0;

            // Ép TextMeshPro cập nhật để tính toán chính xác tổng số ký tự
            currentText.ForceMeshUpdate();
            int totalCharacters = currentText.textInfo.characterCount;

            // 3. Tăng dần số ký tự được phép nhìn thấy (Tạo hiệu ứng chữ chạy)
            for (int visibleCount = 0; visibleCount <= totalCharacters; visibleCount++)
            {
                currentText.maxVisibleCharacters = visibleCount;
                yield return new WaitForSeconds(typingSpeed); // Chờ một chút rồi hiện chữ tiếp theo
            }

            // 4. Đợi một khoảng thời gian ngắn rồi mới chuyển sang Text tiếp theo
            yield return new WaitForSeconds(delayBetweenTexts);
        }

        OnIntroComplete();
    }

    void OnIntroComplete()
    {
        menuButton.SetActive(true);
    }

    public void StartMenu()
    {
        LevelManager.instance.LoadScene("Menu");
    }

}
