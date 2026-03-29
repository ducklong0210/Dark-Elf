using UnityEngine;

public interface IKnockbackable 
{
    //góc ,sức mạnh, hướng
    void Knockback(Vector2 angle, float strength, int direction);
}
