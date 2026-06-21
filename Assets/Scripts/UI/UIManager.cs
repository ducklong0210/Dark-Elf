using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject isActiveContinue;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI diamondText;

    private void Start()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;

        if (isActiveContinue != null)
        {
            if (SaveManager.instance.currentPlayerData.currentHP > 0)
                isActiveContinue.SetActive(true);
            else
                // Nếu chưa có dữ liệu và hp < 0, ẩn nút Continue đi
                isActiveContinue.SetActive(false);
        }

        if (coinText != null)
            coinText.text = SaveManager.instance.currentPlayerData.coins.ToString();
        if (diamondText != null)
            diamondText.text = SaveManager.instance.currentPlayerData.diamons.ToString();
    }

    private void Update()
    {
        if (SaveManager.instance.currentPlayerData != null)
        {
            if (coinText != null)
                coinText.text = SaveManager.instance.currentPlayerData.coins.ToString();
            if (diamondText != null)
                diamondText.text = SaveManager.instance.currentPlayerData.diamons.ToString();
        }
    }

    // Gọi thông qua instance
    public void UpdateCoinText()
    {
    }

    public void UpdateDiamondText()
    {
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