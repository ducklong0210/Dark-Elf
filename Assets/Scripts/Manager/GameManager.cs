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
    
    public void Start()
    {
        if (Application.isMobilePlatform)
        {
            btnControl.SetActive(true);
        }
        else
        {
            btnControl.SetActive(false);
        }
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
    public void ResumeGame()
    {
        btnPause.SetActive(true);
        btnResume.SetActive(false);
        pauseMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
        
    }
    public void PauseGame()
    {
        btnPause.SetActive(false);
        btnResume.SetActive(true);
        pauseMenu.SetActive(true);
        isPaused = true;
        Time.timeScale = 0;
    }
    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit();
    }

    public void OnApplicationQuit()
    {
        Debug.Log("Lưu game ");
    }
}
