using UnityEngine;

public class EnemyState : IState
{
    protected Enemy enemy;
    protected EnemyStateMachine enemyStateMachine;
    protected Core core;
    protected string animBoolName;

    public float startTime { get; protected set; }

    // Constructor để nhận các tham số cần thiết
    protected EnemyState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName)
    {
        this.enemy = enemy;
        this.enemyStateMachine = enemyStateMachine;
        this.animBoolName = animBoolName;
        this.core = enemy.core;
    }

    // bắt đầu state
    public virtual void Enter()
    {
        startTime = Time.time;
        enemy.anim.SetBool(animBoolName, true);
    }

    // kết thúc state
    public virtual void Exit()
    {
        enemy.anim.SetBool(animBoolName, false);
    }

    // cập nhật state
    public virtual void Update()
    {
    }

    // cập nhật state
    public virtual void FixedUpdate()
    {
    }
}