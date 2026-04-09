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
