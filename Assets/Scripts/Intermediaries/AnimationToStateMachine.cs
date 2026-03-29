using UnityEngine;

public class AnimationToStateMachine : MonoBehaviour
{
    public AttackState attackState;

    public void TriggerAttack()
    {
        attackState.TriggerAttack();
    }

    public void FinishAttack()
    {
        attackState.FinishAttack();
    }
    
}
