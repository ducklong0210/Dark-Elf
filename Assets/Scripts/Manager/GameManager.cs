using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // pause game
    private bool isPaused = false;
    public GameObject pauseMenu;
    public GameObject btnPause;
    public GameObject btnResume;

    // button game mobile
    public GameObject btnControl;
    private Player player;

    public void Start()
    {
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
}