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
    public void SetVelocityZero()
    {
        workspace = Vector2.zero;        
        SetFinalVelocity();
    }
// đẩy theo hướng chéo
    public void SetVelocity(float velocity, Vector2 angle, int direction)
    {
        angle.Normalize();
        workspace.Set(angle.x * velocity * direction, angle.y * velocity);
        SetFinalVelocity();
    }
    // đẩy nhân vật theo hướng 
    public void SetVelocity(float velocity, Vector2 direction)
    {
        workspace = direction * velocity;
        SetFinalVelocity();
    }
    
    // thay đổi tốc độ ngang
    public void SetVelocityX(float velocity)
    {
        workspace.Set(velocity, CurrentVelocity.y);
        SetFinalVelocity();
    }

    public void SetVelocityY(float velocity)
    {
        workspace.Set(CurrentVelocity.x, velocity);
        SetFinalVelocity();
    }

   // kiểm tra các vector
    private void SetFinalVelocity()
    {
        if (CanSetVelocity)
        {
            rb2d.linearVelocity = workspace;
            CurrentVelocity = workspace;
        }        
    }
    
    public void CheckIfShouldFlip(int xInput)
    {
        if (xInput != 0 && xInput != FacingDirection)
        {
            Flip();
        }
    }
    // lật mặt quái
    public void Flip()
    {
        FacingDirection *= -1;
        rb2d.transform.Rotate(0.0f, 180.0f, 0.0f); // Xoay 180 độ trục Y
    }
    
    
    
}