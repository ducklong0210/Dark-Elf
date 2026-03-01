using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealthHP;
    [SerializeField] int maxHealthMP;
    public int currentHealthHP; // máu hiện tại
    public int currentHealthMP;

    public PlayerStats playerStats;
    public UnityEvent onDeath;

    public Animator anim;
    private static PlayerHealth instance;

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

    public void TakeDame(int damage)
    {
        currentHealthHP -= damage;
        if (currentHealthHP <= 0)
        {
            currentHealthHP = 0;
            onDeath.Invoke();
        }

        playerStats.UpdateBarHP(currentHealthHP, maxHealthHP);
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
        if (Input.GetKeyDown(KeyCode.Y))
        {
            TakeDame(10);
            if (currentHealthHP > 0)
            {
                anim.SetTrigger("isHurt");
            }
        }
    }
}