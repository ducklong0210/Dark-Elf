using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // pause game
    private bool isPaused = false;
    public GameObject pauseMenu;
    public GameObject informationMenu;
    public GameObject btnPause;
    public GameObject btnResume;
    public GameObject btnInformation;

    // button game mobile
    public GameObject btnControl;
    private Player player;
    public TextMeshProUGUI txtGhostDash;

    public Toggle isControl;

    //Coin
    public TextMeshProUGUI coin;
    public TextMeshProUGUI diamon;
    private int lastDisplayedCoins = int.MinValue;
    private int lastDisplayedDiamonds = int.MinValue;
    private int lastDisplayedGhostDashTenths = int.MinValue;

    // Over
    public GameObject over;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        Time.timeScale = 1f;

        // btnControl.SetActive(Application.isMobilePlatform);
    }

    public void Update()
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            PlayerData data = SaveManager.instance.currentPlayerData;
            if (coin != null)
            {
                if (data.coins != lastDisplayedCoins)
                {
                    coin.text = data.coins.ToString();
                    lastDisplayedCoins = data.coins;
                }
            }
            if (diamon != null)
            {
                if (data.diamons != lastDisplayedDiamonds)
                {
                    diamon.text = data.diamons.ToString();
                    lastDisplayedDiamonds = data.diamons;
                }
            }
        }

        if (player == null)
        {
            player = FindObjectOfType<Player>();
        }

        if (txtGhostDash != null && player != null)
        {
            int ghostDashTenths = Mathf.RoundToInt(
                (Time.deltaTime + player.lastDashTime + player.dashCooldown) * 10f);
            if (ghostDashTenths != lastDisplayedGhostDashTenths)
            {
                txtGhostDash.text = (ghostDashTenths / 10f).ToString("0.0");
                lastDisplayedGhostDashTenths = ghostDashTenths;
            }
        }

        GamePlay();
    }

    // 
    public void GamePlay()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // khi resume game
    public void ResumeGame()
    {
        btnPause.SetActive(true);
        btnResume.SetActive(false);
        pauseMenu.SetActive(false);
        // Bật nút điều khiển nếu Toggle đang ở trạng thái On (mặc định là true nếu không kéo Toggle vào)
        btnControl.SetActive(isControl != null ? isControl.isOn : true);
        informationMenu.SetActive(false);
        AudioManager.instance.ResumGame();
        isPaused = false;
        Time.timeScale = 1f;
    }

    // khi ấn pause game
    public void PauseGame()
    {
        btnPause.SetActive(false);
        btnResume.SetActive(true);
        pauseMenu.SetActive(true);
        btnControl.SetActive(false);
        AudioManager.instance.PauseGame();
        isPaused = true;
        Time.timeScale = 0;
    }

    public void ShowInformation()
    {
        btnInformation.SetActive(true);
        informationMenu.SetActive(true);
        btnPause.SetActive(false);
        btnControl.SetActive(false);
        btnResume.SetActive(true);
        AudioManager.instance.PauseGame();
        isPaused = true;
        Time.timeScale = 0;
    }

    public void isActiveControl(bool isOn)
    {
        btnControl.SetActive(isOn);
    }

    // public void isActiveControl()
    // {
    //     if (isControl.value == 0)
    //     {
    //         btnControl.SetActive(false);
    //     }
    //     else if (isControl.value == 1)
    //     {
    //         btnControl.SetActive(true);
    //     }
    // }


    // hàm này dùng để ẩn các gamemanager ở menu và launch tránh lỗi hiển thị ui ở 2 màn menu
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isMenu = scene.name == "Menu" || scene.name == "MenuNew" || scene.name == "Launch" || scene.name == "";
        bool isGameplay = !isMenu;

        // Bật/tắt toàn bộ các GameObject để ẩn/hiện UI 
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null)
            {
                child.gameObject.SetActive(isGameplay);
            }
        }

        // Nếu là màn chơi gameplay, ẩn các menu phụ ban đầu (Pause, Information, Game Over)
        if (isGameplay)
        {
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (informationMenu != null) informationMenu.SetActive(false);
            if (over != null) over.SetActive(false);

            // Đảm bảo trạng thái nút điều khiển được cập nhật theo cài đặt của Toggle khi vào màn mới
            if (btnControl != null)
            {
                btnControl.SetActive(isControl != null ? isControl.isOn : true);
            }
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void ShowOver()
    {
        over.SetActive(true);
        Time.timeScale = 0;
        AudioManager.instance.PauseGame();
        isPaused = true;
        btnControl.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        btnResume.SetActive(false);
        btnPause.SetActive(true);
        player = FindObjectOfType<Player>();
        // khi quay lại menu thì nhân vật chết -> load dữ liệu từ save vào lại
        if (player != null)
        {
            bool isPlayerDead = player.playerHealth != null && player.playerHealth.currentHealthHP <= 0;

            if (isPlayerDead)
            {
                if (SaveManager.instance != null)
                {
                    SaveManager.instance.LoadPlayerDataInMemory();
                }
            }
            else
            {
                player.SaveDataPlayer();
            }

            Destroy(player.gameObject);
        }
        else
        {
            if (SaveManager.instance != null)
            {
                SaveManager.instance.LoadPlayerDataInMemory();
            }
        }

        Time.timeScale = 1f;
        LevelManager.instance.LoadScene("MenuNew");
    }

    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();
    }

    public void OnApplicationQuit()
    {
        player = FindObjectOfType<Player>();

        if (player != null)
        {
            player.SaveDataPlayer();
            Debug.Log("Lưu game ");
        }
        else
        {
            Debug.Log("Lưu k thành công....");
        }
    }

    public void CoinAdd(int coinTxt)
    {
        SaveManager.instance.currentPlayerData.coins = coinTxt;
        if (coin != null)
        {
            coin.text = SaveManager.instance.currentPlayerData.coins.ToString();
            lastDisplayedCoins = SaveManager.instance.currentPlayerData.coins;
        }
    }

    public void DiamonAdd(int diamonTxt)
    {
        SaveManager.instance.currentPlayerData.diamons = diamonTxt;
        if (diamon != null)
        {
            diamon.text = SaveManager.instance.currentPlayerData.diamons.ToString();
            lastDisplayedDiamonds = SaveManager.instance.currentPlayerData.diamons;
        }
    }
}