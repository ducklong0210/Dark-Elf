// SaveManager: Quản lý ghi và nạp dữ liệu lưu trữ người chơi (PlayerData) từ file JSON cục bộ

using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private static SaveManager _instance;

    public static SaveManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<SaveManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SaveManager");
                    _instance = go.AddComponent<SaveManager>();
                }
            }

            return _instance;
        }
        private set { _instance = value; }
    }


    public PlayerData currentPlayerData;
    public string filePathData;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            filePathData = Application.persistentDataPath + "/PlayerSaveData.dat";
            LoadDataStart();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void LoadDataStart()
    {
        // 1. Kiểm tra xem file Save có tồn tại trên đĩa cứng của thiết bị hay không
        if (File.Exists(filePathData))
        {
            // Đọc toàn bộ chuỗi ký tự JSON từ file lưu trữ
            string jsonData = File.ReadAllText(filePathData);

            // Giải mã chuỗi JSON và chuyển đổi ngược lại thành đối tượng PlayerData
            currentPlayerData = JsonUtility.FromJson<PlayerData>(jsonData);

            // Kiểm tra phòng ngừa: Nếu file rỗng hoặc lỗi giải mã thì tạo mới PlayerData mặc định
            if (currentPlayerData == null)
            {
                currentPlayerData = new PlayerData();
            }

            // Đảm bảo danh sách túi đồ (ownedItemIds) luôn được khởi tạo tránh lỗi Null Reference
            if (currentPlayerData.ownedItemIds == null)
            {
                currentPlayerData.ownedItemIds = new List<string>();
            }

            // Gán giá trị mặc định cho các slot trang bị nếu chúng bị null
            if (currentPlayerData.equippedWeaponId == null) currentPlayerData.equippedWeaponId = "";
            if (currentPlayerData.equippedHelmetId == null) currentPlayerData.equippedHelmetId = "";
            if (currentPlayerData.equippedArmorId == null) currentPlayerData.equippedArmorId = "";
            if (currentPlayerData.equippedPantsId == null) currentPlayerData.equippedPantsId = "";
        }
        else
        {
            // 2. Nếu là lần đầu chạy game (chưa có file save), khởi tạo nhân vật hoàn toàn mới
            currentPlayerData = new PlayerData();
        }
    }

    // khởi taạo nhân vật mới
    public void CreateNewPlayer()
    {
        currentPlayerData = new PlayerData();
        currentPlayerData.hpMaxBase = 120;
        currentPlayerData.mpMaxBase = 120;
        currentPlayerData.damageBase = 20;

        currentPlayerData.hpMax = currentPlayerData.hpMaxBase;
        currentPlayerData.mpMax = currentPlayerData.mpMaxBase;
        currentPlayerData.damage = currentPlayerData.damageBase;

        currentPlayerData.currentHP = currentPlayerData.hpMax;
        currentPlayerData.currentMP = currentPlayerData.mpMax;
        currentPlayerData.coins = 20;
        currentPlayerData.diamons = 10;

        currentPlayerData.ownedItemIds = new List<string>();
        currentPlayerData.equippedWeaponId = "";
        currentPlayerData.equippedHelmetId = "";
        currentPlayerData.equippedArmorId = "";
        currentPlayerData.equippedPantsId = "";

        currentPlayerData.x = -42f;
        currentPlayerData.y = 3f;
        currentPlayerData.z = 0f;

        // Lưu dữ liệu nhân vật mới xuống ổ cứng ngay lập tức
        SavePlayerData();

        LevelManager.instance.LoadScene("MapMain");
    }

    // Ghi toàn bộ dữ liệu hiện tại vào file trữ
    // Ghi toàn bộ dữ liệu hiện tại vào file lưu trữ
    public void SavePlayerData()
    {
        if (currentPlayerData != null && currentPlayerData.currentHP <= 0)
        {
            Debug.LogWarning("Không lưu khi nv die");
            return;
        }

        // chuyển data thành chuổi json
        string data = JsonUtility.ToJson(currentPlayerData);
        // Ghi chuỗi vào ổ cứng
        File.WriteAllText(filePathData, data);
        Debug.Log(" Viết data vào game " + data);
    }

    public void LoadPlayerDataInMemory()
    {
        LoadDataStart();
    }

    public void LoadPlayerData()
    {
        if (File.Exists(filePathData))
        {
            currentPlayerData = JsonUtility.FromJson<PlayerData>(File.ReadAllText(filePathData));
            LevelManager.instance.LoadSceneByIndex(currentPlayerData.level);
        }
    }
}