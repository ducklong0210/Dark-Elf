// Movement: Thành phần Core phụ trách toàn bộ chuyển động vật lý, lật mặt (Flip) và gán tốc độ cho Rigidbody2D

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : CoreComponent
{
    public Rigidbody2D rb2d { get; private set; }

    public int FacingDirection { get; private set; } // hướng nhân vật
    public bool CanSetVelocity { get; set; }
    public Vector2 CurrentVelocity { get; private set; }

    private Vector2 workspace; // tính toán trước khi áp dụng vào

    protected override void Awake()
    {
        base.Awake();
        rb2d = GetComponentInParent<Rigidbody2D>();
        FacingDirection = 1;
        CanSetVelocity = true;
    }

    public void LogicUpdate()
    {
        CurrentVelocity = rb2d.linearVelocity;
    }

    // dừng chuyển động
    // Dừng toàn bộ chuyển động của nhân vật (gán vận tốc bằng 0)
    public void SetVelocityZero()
    {
        // Gán vector tạm thời bằng 0
        workspace = Vector2.zero;
        // Áp dụng vector tạm thời lên Rigidbody2D thực tế
        SetFinalVelocity();
    }

// đẩy theo hướng chéo
    // Đẩy nhân vật theo hướng chéo góc với lực và hướng nhất định
    public void SetVelocity(float velocity, Vector2 angle, int direction)
    {
        // Chuẩn hóa vector góc (đưa độ dài vector về 1) để đảm bảo độ mạnh lực tác động đồng đều
        angle.Normalize();
        // Tính toán lực đẩy: X nhân với hướng quay mặt (direction), Y giữ nguyên lực nâng lên
        workspace.Set(angle.x * velocity * direction, angle.y * velocity);
        SetFinalVelocity();
    }

    // đẩy nhân vật theo hướng chỉ định cụ thể
    public void SetVelocity(float velocity, Vector2 direction)
    {
        // Vận tốc = Hướng di chuyển nhân với tốc độ
        workspace = direction * velocity;
        SetFinalVelocity();
    }

    // thay đổi tốc độ ngang
    public void SetVelocityX(float velocity)
    {
        // Gán vận tốc ngang mới, giữ nguyên vận tốc rơi tự do hiện tại (trục Y)
        workspace.Set(velocity, CurrentVelocity.y);
        SetFinalVelocity();
    }

    // Thay đổi vận tốc theo trục Y (nhảy hoặc rơi tự do)
    public void SetVelocityY(float velocity)
    {
        // Gán vận tốc dọc mới, giữ nguyên vận tốc di chuyển ngang hiện tại (trục X)
        workspace.Set(CurrentVelocity.x, velocity);
        SetFinalVelocity();
    }

    // kiểm tra các vector
    // Áp dụng vector tạm thời (workspace) lên Rigidbody2D của nhân vật để thực thi di chuyển vật lý
    private void SetFinalVelocity()
    {
        if (CanSetVelocity)
        {
            // Gán vận tốc trực tiếp cho Rigidbody2D
            rb2d.linearVelocity = workspace;
            // Lưu lại vận tốc hiện tại để theo dõi ở các hàm Update khác
            CurrentVelocity = workspace;
        }
    }

    // Kiểm tra xem hướng bấm di chuyển (xInput) có ngược hướng mặt hiện tại không để lật nhân vật
    public void CheckIfShouldFlip(int xInput)
    {
        if (xInput != 0 && xInput != FacingDirection)
        {
            Flip();
        }
    }

    // lật mặt quái
    // Lật mặt nhân vật xoay 180 độ quanh trục Y
    public void Flip()
    {
        // Đảo chiều hướng quay mặt (1 thành -1, hoặc -1 thành 1)
        FacingDirection *= -1;
        // Thực thi xoay Transform của nhân vật 180 độ trên trục Y trong không gian 2D
        rb2d.transform.Rotate(0.0f, 180.0f, 0.0f); // Xoay 180 độ trục Y
    }
}