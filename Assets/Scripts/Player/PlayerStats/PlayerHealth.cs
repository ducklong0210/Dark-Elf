using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealthHP; // tạo biến để gán data vào
    public int currentHealthMP;

    public PlayerStats playerStats;
    [SerializeField] private GameObject damepopup; // Prefab hiển thị damage (cần gán trong Inspector)

    public static PlayerHealth instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Khi tải scene mới, tự động tìm UI thanh máu trong scene đó
        playerStats = FindObjectOfType<PlayerStats>();
        UpdateUIHealth();
    }

    // update  hp
    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }

        // Chỉ nạp dữ liệu từ SaveManager ở lần chạy đầu tiên (nếu máu chưa được khởi tạo)
        if (currentHealthHP == 0 && SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            currentHealthHP = SaveManager.instance.currentPlayerData.currentHP;
            currentHealthMP = SaveManager.instance.currentPlayerData.currentMP;
        }

        UpdateUIHealth();
    }

    public void TakeDamage(int damage)
    {
        currentHealthHP -= damage;
        if (currentHealthHP <= 0) currentHealthHP = 0;

        if (damepopup != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, 1f, 0);
            GameObject popupClone = Instantiate(damepopup, spawnPosition, Quaternion.identity, this.transform);
            TMP_Text textOfClone = popupClone.GetComponentInChildren<TMP_Text>();
            if (textOfClone != null)
            {
                textOfClone.text = "-" + damage.ToString();
            }
        }

        UpdateUIHealth();
    }

    public void UpdateUIHealth()
    {
        if (playerStats == null) return;
        playerStats.UpdateBarHP(currentHealthHP, SaveManager.instance.currentPlayerData.hpMax);
        playerStats.UpdateBarMP(currentHealthMP, SaveManager.instance.currentPlayerData.mpMax);
    }

    public void Heal(int healAmount)
    {
        currentHealthHP += healAmount;
        if (currentHealthHP > SaveManager.instance.currentPlayerData.hpMax)
        {
            currentHealthHP = SaveManager.instance.currentPlayerData.hpMax;
        }
    }
    
    private void Update()
    {
    }
}