using UnityEngine;

public class PlayerIdleState : PlayerGroundState
{
    public PlayerIdleState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) 
        : base(_player,_stateMachine,_animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.animator.SetBool(animBoolType,true);
    }

    public override void Exit()
    {
        base.Exit();
        player.animator.SetBool(animBoolType,false);
    }

    public override void Update()
    {
        base.Update();
        if (horizontal != 0 && !player.busyForAttack)
        {
            player.stateMachine.ChangeState(player.moveState);
        }
        if (!player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.fallState);
        }
        if (Input.GetKeyDown(KeyCode.Space) && player.dashColdTime <= 0)
        {
            player.dashColdTime = 2f;
            player.stateMachine.ChangeState(player.dashState);
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            stateMachine.ChangeState(player.primaryAttackState);
        }
    }
}
