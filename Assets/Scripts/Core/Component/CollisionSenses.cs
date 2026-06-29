using UnityEngine;

// xử lý các sự kiện va chạm
public class CollisionSenses : CoreComponent
{
    // kiểm tra va chạm mặt đất
    public Transform GroundCheck
    {
        get => GenericNotImplementedError<Transform>.TryGet(groundCheck, core.transform.parent.name);
        private set => groundCheck = value;
    }

    // kiểm tra va chạm tường
    public Transform WallCheck
    {
        get => GenericNotImplementedError<Transform>.TryGet(wallCheck, core.transform.parent.name);
        private set => wallCheck = value;
    }

    // kiểm tra vực thẳm ngang
    public Transform LedgeCheckHorizontal
    {
        get => GenericNotImplementedError<Transform>.TryGet(ledgeCheckHorizontal, core.transform.parent.name);
        private set => ledgeCheckHorizontal = value;
    }

    // kiểm tra vực thẳm dọc
    public Transform LedgeCheckVertical
    {
        get => GenericNotImplementedError<Transform>.TryGet(ledgeCheckVertical, core.transform.parent.name);
        private set => ledgeCheckVertical = value;
    }

    // kiểm tra va chạm trần nhà
    public Transform CeilingCheck
    {
        get => GenericNotImplementedError<Transform>.TryGet(ceilingCheck, core.transform.parent.name);
        private set => ceilingCheck = value;
    }

    // cấu hình các giá trị casc tia kiểm tra
    public float GroundCheckRadius
    {
        get => groundCheckRadius;
        set => groundCheckRadius = value;
    }

    // khoảng cách kiểm tra tường
    public float WallCheckDistance
    {
        get => wallCheckDistance;
        set => wallCheckDistance = value;
    }

    // layer mặt đất
    public LayerMask WhatIsGround
    {
        get => whatIsGround;
        set => whatIsGround = value;
    }

    // vị trí kiểm tra va chạm
    // tạo các collider để kiểm tra va chạm
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform ledgeCheckHorizontal;
    [SerializeField] private Transform ledgeCheckVertical;
    [SerializeField] private Transform ceilingCheck;

    // bán kính kiểm tra va chạm mặt đất
    [SerializeField] private float groundCheckRadius;

    // khoảng cách kiểm tra tường
    [SerializeField] private float wallCheckDistance;

    // layer mặt đất
    [SerializeField] private LayerMask whatIsGround;

    // tạo các hàm để kiểm tra va chạm     
    // kiểm tra va chạm trần nhà
    public bool Ceiling
    {
        get => Physics2D.OverlapCircle(CeilingCheck.position, groundCheckRadius, whatIsGround);
    }

    // kiểm tra chạm đất
    public bool Ground
    {
        get => Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, whatIsGround);
    }

    // kiểm tra có chạm tường hay không
    public bool WallFront
    {
        get => Physics2D.Raycast(WallCheck.position, Vector2.right * core.Movement.FacingDirection, wallCheckDistance,
            whatIsGround);
    }

    // kiểm tra vực thẳm ngang
    public bool LedgeHorizontal
    {
        get => Physics2D.Raycast(LedgeCheckHorizontal.position, Vector2.right * core.Movement.FacingDirection,
            wallCheckDistance, whatIsGround);
    }

    // kiểm tra vực thẳm dọc
    public bool LedgeVertical
    {
        get => Physics2D.Raycast(LedgeCheckVertical.position, Vector2.down, wallCheckDistance, whatIsGround);
    }

    // kiểm tra tường sau lưng
    public bool WallBack
    {
        get => Physics2D.Raycast(WallCheck.position, Vector2.right * -core.Movement.FacingDirection, wallCheckDistance,
            whatIsGround);
    }
}