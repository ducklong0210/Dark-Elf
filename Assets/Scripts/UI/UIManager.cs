using UnityEngine;

public class UIManager : MonoBehaviour
{
    public void OnClickNewGame()
    {
        // Gọi thông qua instance thì dù bản A hay B đang sống nó vẫn tìm đúng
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