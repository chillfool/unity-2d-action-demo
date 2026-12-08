using UnityEngine;

public class PlayerWallJumpState : PlayerState
{
    float timerCounter;
    public PlayerWallJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) : base(_player, _stateMachine, _animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
        timerCounter = 0.4f;
        player.SetRigidbody2D(-player.faceDir * 2f,player.jumpForce);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (timerCounter < 0)
        {
            player.stateMachine.ChangeState(player.fallState);
        }
        if (player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.idleState);
        }
        if (!player.GroundDetected() && player.WallDetected())
        {
            player.stateMachine.ChangeState(player.slideState);
        }
        timerCounter -= Time.deltaTime;
    }
}
