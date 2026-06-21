using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager instance;
    [Header("UI Panels")] public GameObject tutorialPanel; // Panel tổng chứa toàn bộ tutorial
    [SerializeField] private List<GameObject> tutorialSteps; // Danh sách các bước hướng dẫn

    [Header("Save Key")]
    // key này lưu laại cái hoạt động hướng dẫn
    [SerializeField]
    private string tutorialKey = "HasPlayedTutorial";

    private int currentStepIndex;

    // chọn phím bất kỳ trong Inspector Mặc định là Space
    [SerializeField] private KeyCode nextStepKey = KeyCode.Space;
    [SerializeField] private KeyCode skipTutorialKey = KeyCode.Escape; // skip toàn bộ bằng esc

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        // người mới sẽ hiển thị
        if (PlayerPrefs.GetInt(tutorialKey, 0) == 0)
            StartTutorial();
        else
            // Nếu đã chơi qua rồi thì tắt luôn Panel hướng dẫn
            tutorialPanel.SetActive(false);
    }

    private void Update()
    {
        if (tutorialPanel == null || !tutorialPanel.activeSelf) return;

        if (Input.GetKeyDown(skipTutorialKey)) SkipTutorial();

        switch (currentStepIndex)
        {
            case 3:
                if (Input.GetKeyDown(KeyCode.LeftArrow)) OnNextStepButtonPressed();
                break;
            case 4:
                if (Input.GetKeyDown(KeyCode.RightArrow)) OnNextStepButtonPressed();
                break;
            case 5:
                if (Input.GetKeyDown(KeyCode.UpArrow)) OnNextStepButtonPressed();
                break;
            case 6:
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    OnNextStepButtonPressed();
                break;
            case 7:
                if (Input.GetKeyDown(skipTutorialKey)) OnNextStepButtonPressed();
                break;
            default:
                if (Input.GetKeyDown(nextStepKey)) OnNextStepButtonPressed();
                break;
        }
    }

    // Bắt đầu chuỗi hướng dẫn
    private void StartTutorial()
    {
        tutorialPanel.SetActive(true);
        currentStepIndex = 0;
        UpdateTutorialSteps();
    }

    // Next hướng dẫn sang hướng dẫn tiép
    public void OnNextStepButtonPressed()
    {
        currentStepIndex++;

        // Nếu còn bước tiếp theo thì hiển thị, nếu hết thì hoàn thành tutorial
        if (currentStepIndex < tutorialSteps.Count)
            UpdateTutorialSteps();
        else
            FinishTutorial();
    }

    // Bật bước hiện tại và tắt toàn bộ các bước còn lại
    private void UpdateTutorialSteps()
    {
        for (var i = 0; i < tutorialSteps.Count; i++) tutorialSteps[i].SetActive(i == currentStepIndex);
    }

    // Kết thúc hướng dẫn và lưu lại trạng thái
    private void FinishTutorial()
    {
        // Đánh dấu là đã xem hướng dẫn (gán giá trị là 1)
        PlayerPrefs.SetInt(tutorialKey, 1);
        PlayerPrefs.Save(); // Đảm bảo dữ liệu được ghi xuống ổ cứng

        tutorialPanel.SetActive(false);
        Debug.Log("Tutorial Completed! State Saved.");
    }

    // Bỏ qua hết
    public void SkipTutorial()
    {
        FinishTutorial();
    }
}