using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject isActiveContinue; // check hiện nút continue
    public GameObject isActiveSelectScene; // check hiện nút select scene
    [SerializeField] private TextMeshProUGUI coinText; // hiển thị số coin
    [SerializeField] private TextMeshProUGUI diamondText; // hiển thị số diamond
    private int lastDisplayedCoins = int.MinValue;
    private int lastDisplayedDiamonds = int.MinValue;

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

        if (isActiveSelectScene != null)
        {
            if (SaveManager.instance.currentPlayerData.currentHP > 0)
                isActiveSelectScene.SetActive(true);
            else
                isActiveSelectScene.SetActive(false);
        }

        if (coinText != null)
        {
            coinText.text = SaveManager.instance.currentPlayerData.coins.ToString();
            lastDisplayedCoins = SaveManager.instance.currentPlayerData.coins;
        }
        if (diamondText != null)
        {
            diamondText.text = SaveManager.instance.currentPlayerData.diamons.ToString();
            lastDisplayedDiamonds = SaveManager.instance.currentPlayerData.diamons;
        }
    }

    private void Update()
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            if (coinText != null)
            {
                int coins = SaveManager.instance.currentPlayerData.coins;
                if (coins != lastDisplayedCoins)
                {
                    coinText.text = coins.ToString();
                    lastDisplayedCoins = coins;
                }
            }
            if (diamondText != null)
            {
                int diamonds = SaveManager.instance.currentPlayerData.diamons;
                if (diamonds != lastDisplayedDiamonds)
                {
                    diamondText.text = diamonds.ToString();
                    lastDisplayedDiamonds = diamonds;
                }
            }
        }
    }

    // Gọi thông qua instance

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