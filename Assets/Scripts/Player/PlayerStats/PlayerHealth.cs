using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float maxHealthHP;
    [SerializeField] float maxHealthMP;
    public float currentHealthHP; // máu hiện tại
    public float currentHealthMP;

    public PlayerStats playerStats;
    public UnityEvent onDeath;

    private static PlayerHealth instance;
    private Core core;
    private Animator anim;
    private Enemy enemy;
    public static PlayerHealth gI()
    {
        return instance;
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        anim = GetComponent <Animator>();
    }

    private void OnEnable()
    {
        onDeath.AddListener(Death);
    }

    private void OnDisable()
    {
        onDeath.RemoveListener(Death);
    }

    // update  hp
    private void Start()
    {
        currentHealthHP = maxHealthHP;
        playerStats.UpdateBarHP(currentHealthHP, maxHealthHP);
        currentHealthMP = maxHealthMP;
        playerStats.UpdateBarHP(currentHealthMP, maxHealthMP);
    }

    [SerializeField]private GameObject damepopup; // Prefab hiển thị damage (cần gán trong Inspector)
    public void AttackPlayer(float damage)
    {
        currentHealthHP -= damage;
        if (currentHealthHP <= 0)
        {
            currentHealthHP = 0;
            onDeath.Invoke();
        }

        if (damepopup != null)
        {
            // Thêm chiều cao để chữ hiện trên đầu (khoảng 1.5f), và gắn (parent) vào `transform` để nó chạy theo Player
            Vector3 spawnPosition = transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), 1.5f, 0);
            GameObject damageTextInstance = Instantiate(damepopup, spawnPosition, Quaternion.identity, transform);
            
            // Lấy TextMeshPro component từ instance và gán số damage
            damageTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = damage.ToString();
            
            // Lấy Animator từ instance và chạy animation tương ứng
            // Animator damageTextAnimator = damageTextInstance.GetComponent<Animator>();
            if (anim != null)
            {
                anim.Play("normalPlayer");
            }
        }
        playerStats.UpdateBarHP(currentHealthHP, maxHealthHP);
    }

    public void AttackEnemy(float damage)
    {
        enemy.currentHealth -= damage;
        if (currentHealthHP <= 0)
        {
            currentHealthHP = 0;
            onDeath.Invoke();
        }
        if (damepopup != null)
        {
            // Thêm chiều cao để chữ hiện trên đầu (khoảng 1.5f), và gắn (parent) vào `transform` để nó chạy theo Player
            Vector3 spawnPosition = transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), 1.5f, 0);
            GameObject damageTextInstance = Instantiate(damepopup, spawnPosition, Quaternion.identity, transform);
            
            // Lấy TextMeshPro component từ instance và gán số damage
            damageTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = damage.ToString();
            
            // Lấy Animator từ instance và chạy animation tương ứng
            // Animator damageTextAnimator = damageTextInstance.GetComponent<Animator>();
            if (anim != null)
            {
                anim.Play("normalPlayer");
            }
        }
    }
    

    public void Death()
    {
        if (anim != null)
        {
            anim.SetTrigger("isDeath");
        }

        Destroy(gameObject, 1f);
    }

    private void Update()
    {
       
    }
}