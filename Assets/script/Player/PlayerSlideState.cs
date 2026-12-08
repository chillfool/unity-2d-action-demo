using UnityEngine;

public class PlayerSlideState : PlayerState
{
    public PlayerSlideState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) 
        : base(_player, _stateMachine, _animBoolType)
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
        player.animator.SetBool(animBoolType, false);
    }

    public override void Update()
    {
        base.Update();
        if (Input.GetKey(KeyCode.S))
        {
            player.rigid.linearVelocityY = 1.5f * player.rigid.linearVelocityY;
        }
        else if (Input.GetKey(KeyCode.W))//实力强了可以回来添加悬停功能
        {
            player.rigid.linearVelocityY = 0.000000000001f * player.rigid.linearVelocityY;
        }
        else
        {
            player.rigid.linearVelocityY = 0.8f * player.rigid.linearVelocityY;
        }
        if (horizontal != 0 && horizontal * player.faceDir < 0)
        {
            player.FlipController(horizontal);
            player.stateMachine.ChangeState(player.idleState);
        }
        if (Input.GetKeyDown(KeyCode.L) && !player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.wallJumpState);
        }
        if (player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.idleState);
        }
    }
}
