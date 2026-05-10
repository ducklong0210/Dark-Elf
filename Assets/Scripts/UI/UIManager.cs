using UnityEngine;

public class UIManager : MonoBehaviour
{
        // Gọi thông qua instance
    public void OnClickNewGame()
    {
        SaveManager.instance.CreateNewPlayer();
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