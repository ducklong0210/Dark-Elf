using UnityEngine;

public class EnemyState : IState
{
    protected Enemy enemy;
    protected EnemyStateMachine enemyStateMachine;
    protected Core core;
    protected string animBoolName;

    public float startTime { get; protected set; }

    protected EnemyState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName)
    {
        this.enemy = enemy;
        this.enemyStateMachine = enemyStateMachine;
        this.animBoolName = animBoolName;
        this.core = enemy.core;
    }

    public virtual void Enter()
    {
        startTime = Time.time;
        enemy.anim.SetBool(animBoolName, true);
    }

    public virtual void Exit()
    {
        enemy.anim.SetBool(animBoolName, false);
    }

    public virtual void Update()
    {
    }

    public virtual void FixedUpdate()
    {
    }
}