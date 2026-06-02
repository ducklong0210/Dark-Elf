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
    public GameObject skipButton;
    
    private Coroutine introCoroutine; //quản lý  Coroutine khi bấm Skip
    private bool isIntroFinished = false;
    private void Start()
    {
        //Ẩn toàn bộ 4 text đi khi vừa vào game
        foreach (TextMeshPro txt in introTexts)
        {
            if (txt != null)
            {
                txt.gameObject.SetActive(false);
            }
        }
        if (menuButton != null) menuButton.SetActive(false);
        if (skipButton != null) skipButton.SetActive(true); // Hiện nút skip khi đang chạy intro
        
        // Lưu Coroutine vào biến để kiểm soát
        introCoroutine = StartCoroutine(PlayIntroSequence());
    }

   private IEnumerator PlayIntroSequence()
    {
        // Duyệt qua lần lượt từ Text 1 đến Text 4
        for (int i = 0; i < introTexts.Length; i++)
        {
            TextMeshPro currentText = introTexts[i];
            if (currentText == null) continue;
            // hiển thị
            currentText.gameObject.SetActive(true);
            //  đặt ky tự dau tien = 0
            currentText.maxVisibleCharacters = 0;

            // cập nhật để tính toán chính xác tổng số ký tự
            currentText.ForceMeshUpdate();
            int totalCharacters = currentText.textInfo.characterCount;

            // Tăng dần số ký tự được phép nhìn thấy (Tạo hiệu ứng chữ chạy)
            for (int visibleCount = 0; visibleCount <= totalCharacters; visibleCount++)
            {
                currentText.maxVisibleCharacters = visibleCount;
                yield return new WaitForSeconds(typingSpeed);// tốc độ hiển thi
            }

            // chuyen text
            yield return new WaitForSeconds(delayBetweenTexts);
        }

        OnIntroComplete();
    }
    public void OnClickSkip()
    {
        if (isIntroFinished) return; // Nếu xong rồi thì không làm gì cả

        // Dừng ngay lập tức tiến trình chữ chạy đang diễn ra
        if (introCoroutine != null)
        {
            StopCoroutine(introCoroutine);
        }

        // hiện toàn bộ chữ ra 
        foreach (TextMeshPro txt in introTexts)
        {
            if (txt != null)
            {
                txt.gameObject.SetActive(true);
                txt.maxVisibleCharacters = txt.text.Length; // Hiện full chữ
            }
        }

        // Kết thúc Intro
        OnIntroComplete();
    }

    private void OnIntroComplete()
    {
        isIntroFinished = true;
        
        if (menuButton != null) menuButton.SetActive(true);
        if (skipButton != null) skipButton.SetActive(false);
    }

    public void StartMenu()
    {
        LevelManager.instance.LoadScene("MapMain");
    }
    public void OnClickNewGame()
    {
        SaveManager.instance.CreateNewPlayer();
    }
}
