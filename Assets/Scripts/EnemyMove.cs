using System;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [SerializeField] private float speed = 2f; // tốc độ di chuyển của quái
    [SerializeField] private float distance = 5f; // khoảng cách của quái di chuyển
    [SerializeField] private float attackCooldown = 1.5f; // Thời gian chờ giữa 2 lần tấn công
    private float nextAttackTime = 0f;
    private Vector3 startPos; // vị trí ban đầu
    private bool movingRight = true; // kiểm tra quái đang di chuyển qua bên phải hay trái
    private float moveAttackPlayer = 2f;
    private float detectionRange = 50f; // phạm vi phát hiện có player

    private Transform player;
    private Animator animator;

    private PlayerHealth playerHealth;

    void Start()
    {
        startPos = transform.position;
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        float playerDistance = Vector3.Distance(player.position, transform.position);
        if (playerDistance < moveAttackPlayer)
        {
            if (Time.time >= nextAttackTime)
            {
                LookAtPlayer();
                EnemyAttacking();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else if (playerDistance < detectionRange)
        {
            EnemyRunning();
        }
        else
        {
            EnemyIdle();
        }
    }

    private void EnemyRunning()
    {
        animator.SetBool("isRunning", true);
        float leftBound = startPos.x - distance;
        float rightBound = startPos.x + distance;
        if (movingRight)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            if (transform.position.x >= rightBound)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
            if (transform.position.x <= leftBound)
            {
                movingRight = true;
                Flip();
            }
        }
    }

    private void EnemyIdle()
    {
        animator.SetBool("isRunning", false);
    }

    private void EnemyAttacking()
    {
        if (playerHealth != null)
        {
            playerHealth.AttackPlayer(10);
        }

        animator.SetTrigger("isAttacking");
    }

    void Flip()
    {
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
    
    private void LookAtPlayer()
    {
        // So sánh trục X của Player và Quái để biết Player đang ở bên nào
        // Nếu Player ở bên phải quái VÀ quái đang quay mặt sang trái (!movingRight)
        if (player.position.x > transform.position.x && !movingRight)
        {
            movingRight = true;
            Flip(); // Quay mặt sang phải
        }
        // Nếu Player ở bên trái quái VÀ quái đang quay mặt sang phải (movingRight)
        else if (player.position.x < transform.position.x && movingRight)
        {
            movingRight = false;
            Flip(); // Quay mặt sang trái
        }
    }
}