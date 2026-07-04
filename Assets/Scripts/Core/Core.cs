// Core: Trọng tâm quản lý các thành phần cốt lõi của nhân vật như Di chuyển (Movement), Va chạm (CollisionSenses), Chiến đấu (Combat)

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Core : MonoBehaviour
{
    private Movement movement;
    private CollisionSenses collisionSenses;
    private Combat combat;
    
    public Movement Movement
    {
        get => GenericNotImplementedError<Movement>.TryGet(movement, transform.name);
        private set => movement = value;
    }

    public CollisionSenses CollisionSenses
    {
        get => GenericNotImplementedError<CollisionSenses>.TryGet(collisionSenses, transform.parent.name);
        private set => collisionSenses = value;
    }

    public Combat Combat
    {
        get => GenericNotImplementedError<Combat>.TryGet(combat, transform.parent.name);
        private set => combat = value;
    }

    private void Awake()
    {
        Movement = GetComponentInChildren<Movement>();
        CollisionSenses = GetComponentInChildren<CollisionSenses>();
        Combat = GetComponentInChildren<Combat>();
    }

    // Cập nhật logic vật lý và combat mỗi frame
    public void LogicUpdate()
    {
        Movement.LogicUpdate();
        // Chỉ gọi khi Combat component tồn tại — một số Enemy (vd: Succubus) có thể chưa gắn Combat
        if (combat != null) Combat.LogicUpdate();
    }
}