using UnityEngine;

public class PlayerStateMachine
{
    public PlayerState currentState {  get; private set; }//为什么这儿要设置为public呢？

    public void Initialize(PlayerState _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }
    public void ChangeState(PlayerState _newState)
    {
        currentState.Exit();
        currentState = _newState;
        currentState.Enter();
    }

    public void ResponsePlayerPrimaryAttackTrigger()
    {
        ((PlayerPrimaryAttackState)currentState).attackFinished = true;
    }

    public void ResponsePlayerAttackDashTrigger()
    {
        ((PlayerAttackDashState)currentState).attackFinished = true;
    }

}
