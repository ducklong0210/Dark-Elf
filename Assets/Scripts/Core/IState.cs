// Định nghĩa giao diện (interface) cho tất cả các trạng thái (State) trong hệ thống FSM

using UnityEngine;

public interface IState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
}