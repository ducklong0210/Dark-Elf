using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public int coin;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.CoinAdd(coin);
        }
    }

    public void SetCoin(int coins)
    {
        coin = coins;
        if (GameManager.instance != null)
        {
            GameManager.instance.CoinAdd(coin);
        }
    }

    public int GetCoin()
    {
        return coin;
    }

    public void IncrementCoin()
    {
        coin++;
        GameManager.instance.CoinAdd(coin);
    }
}