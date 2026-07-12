using UnityEngine;

public class DiamonManager : MonoBehaviour
{
    public static DiamonManager instance;
    public int diamon;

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
            GameManager.instance.DiamonAdd(diamon);
        }
    }

    // set số kim cương
    public void SetDiamon(int diamons)
    {
        diamon = diamons;
        if (GameManager.instance != null)
        {
            GameManager.instance.DiamonAdd(diamon);
        }
    }

    // lấy số kim cương
    public int GetDiamon()
    {
        return diamon;
    }

    // cộng thêm 1 kim cương
    public void IncrementDiamon()
    {
        diamon++;
        GameManager.instance.DiamonAdd(diamon);
    }
}