using UnityEngine;

public class MoveState : EnemyState
{
    protected D_MoveState stateData;

    public MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_MoveState stateData) :
        base(enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void Enter()
    {
        base.Enter();
        CheckAndPointToHome();
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);

        // Xác định ranh giới khu vực tuần tra
        float rightBound = enemy.startPos.x + stateData.moveDistance;
        float leftBound = enemy.startPos.x - stateData.moveDistance;

        // kiểm tra mép vực và tường
        if (!core.CollisionSenses.LedgeVertical || core.CollisionSenses.WallFront)
        {
            ChangeToIdleState();
            return;
        }
        // quai sang phải và vị trí của enemy lớn hơn hoặc bằng điểm bên phải sẽ quay đầu lại
        if (core.Movement.FacingDirection == 1 &&
            enemy.transform.position.x >= enemy.startPos.x + stateData.moveDistance)
        {
            ChangeToIdleState();
            if (enemy.transform.position.x > rightBound || enemy.transform.position.x < leftBound)
            {
                //  check hướng để đảm bảo nó về vị trí ban đầu
                CheckAndPointToHome();
            }
        }
        else if (core.Movement.FacingDirection == -1 &&
                 enemy.transform.position.x <= enemy.startPos.x - stateData.moveDistance)
        {
            ChangeToIdleState();
            if (enemy.transform.position.x > rightBound || enemy.transform.position.x < leftBound)
            {
                //  check hướng để đảm bảo nó về vị trí ban đầu
                CheckAndPointToHome();
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    
    private void ChangeToIdleState()
    {
        enemy.enemyIdleState.SetFlipAfterIdle(true, this);
        enemyStateMachine.ChangeState(enemy.enemyIdleState);
    }

    // quái định vị lại nhà và lật mặt cho đúng hướng 
    private void CheckAndPointToHome()
    {
        // tạo 2 điểm giới hạn trung tâm là nhân vật 
        float rightBound = enemy.startPos.x + stateData.moveDistance;
        float leftBound = enemy.startPos.x - stateData.moveDistance;
        // Nếu sang bên phải  lật sang trái để về vị trí ban dau
        if (enemy.transform.position.x > rightBound && core.Movement.FacingDirection == 1)
        {
            core.Movement.Flip();
        }
        // Nếu sang bên trái lật sang phải để về vị trí ban dau
        else if (enemy.transform.position.x < leftBound && core.Movement.FacingDirection == -1)
        {
            core.Movement.Flip();
        }
    }
}