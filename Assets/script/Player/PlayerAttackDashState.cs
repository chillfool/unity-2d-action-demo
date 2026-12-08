using UnityEngine;

public class PlayerAttackDashState : PlayerState
{
    public bool attackFinished;
    public PlayerAttackDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) : base(_player, _stateMachine, _animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
        attackFinished = false;
        player.animator.SetBool(animBoolType,true);
    }

    public override void Exit()
    {
        base.Exit();
        player.animator.SetBool(animBoolType, false);
    }

    public override void Update()
    {
        base.Update();
        if (attackFinished)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
