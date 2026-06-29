// AnimationToStateMachine: Lớp trung gian nhận sự kiện hoạt ảnh từ Animator để báo lại cho State Machine (thường cho Enemy)

using UnityEngine;

public class AnimationToStateMachine : MonoBehaviour
{
    public AttackState attackState;

    public void TriggerAttack()
    {
        if (attackState != null)
            attackState.TriggerAttack();
        else
            Debug.LogWarning("AnimationToStateMachine: attackState chưa được gán!");
    }

    public void FinishAttack()
    {
        if (attackState != null)
            attackState.FinishAttack();
        else
            Debug.LogWarning("AnimationToStateMachine: attackState chưa được gán!");
    }
}