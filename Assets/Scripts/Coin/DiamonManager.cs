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

    public void SetDiamon(int diamons)
    {
        diamon = diamons;
        if (GameManager.instance != null)
        {
            GameManager.instance.DiamonAdd(diamon);
        }
    }

    public int GetDiamon()
    {
        return diamon;
    }

    public void IncrementDiamon()
    {
        diamon++;
        GameManager.instance.DiamonAdd(diamon);
    }
}
