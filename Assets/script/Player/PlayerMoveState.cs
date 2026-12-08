using UnityEngine;

public class PlayerMoveState : PlayerGroundState
{
    public PlayerMoveState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) 
        : base(_player,_stateMachine,_animBoolType)
    {
        
    }
    public override void Enter()
    {
        base.Enter();
        player.animator.SetBool(animBoolType, true);
    }

    public override void Exit() 
    {
        base.Exit();
        player.animator.SetBool(animBoolType, false);
    }

    public override void Update()
    {
        base.Update();
        Debug.Log("MOVE " + horizontal);
        if (horizontal == 0)
        {
            player.stateMachine.ChangeState(player.idleState);
        }
        else
        {
            player.FlipController(horizontal);
            player.SetRigidbody2D(horizontal * player.moveSpeed, player.rigid.linearVelocityY);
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
