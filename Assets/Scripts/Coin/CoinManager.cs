using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public int coin; // số coin

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        // check nếu có gamemanager thì add coin
        if (GameManager.instance != null)
        {
            GameManager.instance.CoinAdd(coin);
        }
    }

    // set coin và add cho gamemanager
    public void SetCoin(int coins)
    {
        coin = coins;
        if (GameManager.instance != null)
        {
            GameManager.instance.CoinAdd(coin);
        }
    }

    // lấy ra số coin
    public int GetCoin()
    {
        return coin;
    }

    // tăng coin
    public void IncrementCoin()
    {
        coin++;
        GameManager.instance.CoinAdd(coin);
    }
}