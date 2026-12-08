using UnityEngine;

public class PlayerAirState : PlayerState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) 
        : base(_player, _stateMachine, _animBoolType)
    {
        
    }

    public override void Enter()
    {
        base.Enter();
        player.animator.SetBool("isGrounded", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.animator.SetFloat("yVelocity", player.rigid.linearVelocityY);//试一下阈值问题
        player.FlipController(horizontal);
        player.SetRigidbody2D(horizontal * player.moveSpeed * 0.8f, player.rigid.linearVelocityY);

        if (player.WallDetected())
        {
            player.stateMachine.ChangeState(player.slideState);
            player.animator.SetBool("isGrounded", true);
        }
    }

}
