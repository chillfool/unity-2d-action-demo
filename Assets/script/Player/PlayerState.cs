using UnityEngine;

public class PlayerState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected string animBoolType;
    protected float horizontal;
    public PlayerState(Player _player, PlayerStateMachine _stateMachine, string _animBoolType)
    {
        this.player = _player;
        this.stateMachine = _stateMachine;
        this.animBoolType = _animBoolType;
    }
    /*
     继承的深度代表了动作的优先级，毕竟一个帧内收到的按键数不是一，放在最后保证最后执行
     */
    public virtual void Enter()
    {
        /*
         Enter函数是对进入这个状态的预先准备，只能进行不干扰当前状态完成它的update的操作，否则就会导致
        例如上升途中冲刺结果因为冻结y导致fall检测成立而取消了dash
         */
        horizontal = Input.GetAxisRaw("Horizontal");
        //如果这儿不更新，那么在enter方法里面使用虚拟轴会导致因为对象之间的隔离而出现两个水平轴数值不一致的问题
        //参考去除这儿后，移动和攻击方向有时候不一致
    }

    public virtual void Exit()
    {

    }

    public virtual void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
    }
}
