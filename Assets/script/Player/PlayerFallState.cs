using UnityEngine;

public class PlayerFallState : PlayerAirState
{
    public PlayerFallState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType)
        : base(_player, _stateMachine, _animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        player.animator.SetBool(animBoolType, true);
    }

    public override void Update()
    {
        base.Update();
        if (player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.idleState);
        }
        if (Input.GetKeyDown(KeyCode.Space) && player.dashColdTime <= 0)
        {
            player.dashColdTime = 2f;
            player.stateMachine.ChangeState(player.dashState);
        }
    }
}
