// BagUI: Quản lý trạng thái đóng/mở giao diện Túi đồ / Cửa hàng, tạm dừng và tiếp tục game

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


    // Mở túi đồ, tạm dừng thời gian game và âm thanh game
    public void OpenBag()
    {
        Time.timeScale = 0f;
        tab_inventory.SetActive(true);
        tab_bag.SetActive(true);
        tab_exit.SetActive(true);
        AudioManager.instance.PauseGame();
    }

    // Đóng túi đồ, khôi phục thời gian game và âm thanh game
    public void CloseBag()
    {
        Time.timeScale = 1f;
        tab_inventory.SetActive(false);
        tab_bag.SetActive(false);
        tab_exit.SetActive(false);
        AudioManager.instance.ResumGame();
    }
}