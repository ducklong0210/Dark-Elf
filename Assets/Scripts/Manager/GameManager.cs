using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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

    //Coin
    public TextMeshProUGUI coin;

    // Over
    public GameObject over;
    public void Start()
    {
        if (instance == null)
        {
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        Time.timeScale = 1f;

        // btnControl.SetActive(Application.isMobilePlatform);
    }

    public void Update()
    {
        GamePlay();
    }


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
        btnControl.SetActive(true);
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
        player = FindObjectOfType<Player>();

        if (player != null)
        {
            player.SaveDataPlayer();
        }

        Time.timeScale = 1f;
        LevelManager.instance.LoadScene("Menu");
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
        if (coin != null)
        {
            coin.text = coinTxt.ToString();
        }
    }
}