using UnityEngine;

public class PlayerPrimaryAttackState : PlayerState
{
    public bool attackFinished;
    public int attackCounter;
    public float lastAttackTime;
    public float attackWindow;
    public int attackNum;//普通攻击类型数量
    public int attackDir;
    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType) : base(_player, _stateMachine, _animBoolType)
    {
        attackCounter = 0;
        lastAttackTime = 0f;
        attackWindow = 1.5f;
        attackNum = 2;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Attack " + horizontal);
        attackFinished = false;
        player.animator.SetBool(animBoolType, true);
        if (Time.time > lastAttackTime + attackWindow)
        {
            attackCounter = 0;
        }
        else
        {
            attackCounter += 1;
            attackCounter %= attackNum;
        }
        player.animator.SetInteger("AttackCounter",attackCounter);
        CalAttackDir();
        player.SetRigidbody2D(player.attackMovement[attackCounter].x * attackDir,
            player.attackMovement[attackCounter].y);
        player.animator.speed = player.attackSpeed;
    }

    public override void Exit()
    {
        base.Exit();
        lastAttackTime = Time.time;
        player.animator.SetBool(animBoolType, false);
        player.CallBusyForAttack();
        player.animator.speed = 1f;
    }

    public override void Update()
    {
        base.Update();
        if (attackFinished)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public void CalAttackDir()
    {
        if (horizontal == 0)
        {
            attackDir =  player.faceDir;
        }
        else
        {
            attackDir =  (int)horizontal;
            player.FlipController(horizontal);
        }
    }
}
