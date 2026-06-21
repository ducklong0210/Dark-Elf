using UnityEngine;

public class BagUI : MonoBehaviour
{
    [Header("UI Bag")] public GameObject img_btn_bag;
    public GameObject tab_inventory;
    public GameObject tab_bag;
    public GameObject tab_exit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        img_btn_bag.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OpenBag()
    {
        Time.timeScale = 0f;
        tab_inventory.SetActive(true);
        tab_bag.SetActive(true);
        tab_exit.SetActive(true);
        AudioManager.instance.PauseGame();
    }

    public void CloseBag()
    {
        Time.timeScale = 1f;
        tab_inventory.SetActive(false);
        tab_bag.SetActive(false);
        tab_exit.SetActive(false);
        AudioManager.instance.ResumGame();
    }
}