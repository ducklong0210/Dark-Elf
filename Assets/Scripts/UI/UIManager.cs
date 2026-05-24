using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject isActiveContinue;
    
    void Start()
    {
        if (SaveManager.instance == null) return;
        if (SaveManager.instance.currentPlayerData != null && SaveManager.instance.currentPlayerData.currentHP > 0)
        {
            isActiveContinue.SetActive(true);
        }
        else
        {
            // Nếu chưa có dữ liệu và hp < 0, ẩn nút Continue đi
            isActiveContinue.SetActive(false);
        }
    }

    // Gọi thông qua instance
    public void OnClickNewGame()
    {
        SaveManager.instance.CreateNewPlayer();
    }
    public void OnClickLaunch()
    {
        LevelManager.instance.LoadScene("Launch");
    }
    public void OnClickContinue()
    {
        SaveManager.instance.LoadPlayerData();
    }

    public void OnClickQuit()
    {
        Application.Quit();
    }
}