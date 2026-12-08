using UnityEngine;

public class PlayerDashState : PlayerState
{

    private float dashContinueTime;
    private bool tryAttack;
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) 
        : base(_player, _stateMachine, _animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
        tryAttack = false;
        player.animator.SetBool(animBoolType, true);
        player.rigid.linearVelocityX = player.dashSpeed * player.faceDir;
        player.rigid.linearVelocityY = 0f;
        dashContinueTime = player.dashContinueTime;
    }

    public override void Exit()
    {
        base.Exit();
        player.rigid.linearVelocityX = 0;
        player.animator.SetBool(animBoolType, false);
    }

    public override void Update()
    {
        base.Update();
        if (Input.GetKeyDown(KeyCode.J))
        {
            tryAttack = true;
        }

        if (dashContinueTime <= 0 && !player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.fallState);
        }
        else if (dashContinueTime <= 0 && player.GroundDetected() && tryAttack)
        {
            stateMachine.ChangeState(player.attackDashState);
        }
        else if (dashContinueTime <= 0 && player.GroundDetected())
        {
            player.stateMachine.ChangeState(player.idleState);
        }
        else
        {
            player.rigid.linearVelocityX = player.dashSpeed * player.faceDir;
            player.rigid.linearVelocityY = 0f;
        }
        if (!player.GroundDetected() && player.WallDetected())
        {
            player.stateMachine.ChangeState(player.slideState);
        }
        dashContinueTime -= Time.deltaTime;
    }
}
