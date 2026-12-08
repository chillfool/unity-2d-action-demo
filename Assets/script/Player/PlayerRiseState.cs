using UnityEngine;

public class PlayerRiseState : PlayerAirState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerRiseState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType)
        : base(_player, _stateMachine, _animBoolType)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.animator.SetBool(animBoolType, false);
        player.rigid.linearVelocityY = player.jumpForce;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (player.rigid.linearVelocityY <= 0)
        {
            player.stateMachine.ChangeState(player.fallState);
        }
        if (Input.GetKeyDown(KeyCode.Space) && player.dashColdTime <= 0)
        {
            player.dashColdTime = 2f;
            player.animator.SetBool("isGrounded", true);
            player.stateMachine.ChangeState(player.dashState);
        }
    }
}
