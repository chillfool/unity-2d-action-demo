using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
public class Player : MonoBehaviour
{

    [Header("PlayerBusy")]
    #region Busy
    public bool busyForAttack {  get; private set; }
    #endregion

    [Header("AttackDetails")]
    #region AttackDetails
    public Vector2[] attackMovement { get; private set; }
    #endregion

    [Header("Ability")]
    #region Ability
    public float jumpForce;
    public float moveSpeed;
    public float dashSpeed;
    public float attackSpeed;
    public float dashContinueTime;
    #endregion

    [Header("ColdTime")]
    #region ColdTime
    public float dashColdTime;
    #endregion

    [Header("CollisionCheck")]
    #region CollisionCheck
    [SerializeField] private GameObject wallCheck;
    [SerializeField] private GameObject groundCheck;
    [SerializeField] private float wallCheckDistence;
    [SerializeField] private float groundCheckDistence;
    #endregion

    [Header("LayerType")]
    #region LayerType
    [SerializeField] private LayerMask whatIsWall;
    [SerializeField] private LayerMask whatIsGround;
    #endregion

    public Rigidbody2D rigid;
    public Animator animator {  get; private set; }
    public int faceDir;
    public PlayerStateMachine stateMachine {  get; private set; }
    private bool isFaceRight;

    #region State
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerRiseState riseState { get; private set; }
    public PlayerFallState fallState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerSlideState slideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerAttackDashState attackDashState { get; private set; }
    #endregion

    private void Awake()
    {
        InitialPlayerState();
        InitialPlayerVar();
    }

    private void Start()
    {
        InitialPlayerComponent();
        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        FlashColdTime();
        stateMachine.currentState.Update();
    }

    public void CallBusyForAttack()
    {
        StartCoroutine("BusyForAttack",0.15f);
    }

    IEnumerator BusyForAttack(float _second)
    {
        busyForAttack = true;
        yield return new WaitForSeconds(_second);
        busyForAttack = false;
    }

    public void SetRigidbody2D(float x,float y)
    {
        rigid.linearVelocity = new Vector2(x,y);
    }

    public void FlashColdTime()
    {
        if (dashColdTime > 0)
        {
            dashColdTime -= Time.deltaTime;
        }
    }

    #region Flip
    public void Flip()
    {
        isFaceRight = !isFaceRight;
        faceDir = -faceDir;
        transform.Rotate(0, 180, 0);
        //Vector3 scale = transform.localScale;
        //scale.x = -scale.x;
        //transform.localScale = scale;
    }

    public void FlipController(float x)
    {
        if (x > 0 && !isFaceRight || x < 0 && isFaceRight)
        {
            Flip();
        }
    }
    #endregion

    #region Collision
    public bool GroundDetected() => 
        Physics2D.Raycast(groundCheck.transform.position,Vector2.down,groundCheckDistence,whatIsGround);

    public bool WallDetected() =>
        Physics2D.Raycast(wallCheck.transform.position,(transform.localScale.x > 0) ? 
            Vector2.right : Vector2.left, wallCheckDistence, whatIsWall);

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundCheck.transform.position,
            new Vector3(groundCheck.transform.position.x,
            groundCheck.transform.position.y-groundCheckDistence,
            groundCheck.transform.position.z));
        float temp = (transform.localScale.x > 0) ? wallCheckDistence : -wallCheckDistence;
        Gizmos.DrawLine(wallCheck.transform.position,
            new Vector3(wallCheck.transform.position.x + temp,
            wallCheck.transform.position.y,
            wallCheck.transform.position.z));
    }
    #endregion

    public void CallPlayerPrimaryAttackTrigger()
    {
        stateMachine.ResponsePlayerPrimaryAttackTrigger();
    }

    public void CallPlayerAttackDashTrigger()
    {
        stateMachine.ResponsePlayerAttackDashTrigger();
    }

    public void InitialPlayerState()
    {
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "isIdle");
        moveState = new PlayerMoveState(this, stateMachine, "isMove");
        riseState = new PlayerRiseState(this, stateMachine, "isGrounded");
        fallState = new PlayerFallState(this, stateMachine, "isGrounded");
        dashState = new PlayerDashState(this, stateMachine, "isDash");
        slideState = new PlayerSlideState(this, stateMachine, "isSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "isWallJump");
        primaryAttackState = new PlayerPrimaryAttackState(this, stateMachine, "InPrimaryAttack");
        attackDashState = new PlayerAttackDashState(this, stateMachine, "isAttackDash");
    }

    public void InitialPlayerVar()
    {
        jumpForce = 8f;
        moveSpeed = 2f;
        dashSpeed = 4f;
        attackSpeed = 1.5f;
        isFaceRight = true;
        faceDir = 1;
        dashContinueTime = 0.3f;
        attackMovement = new Vector2[2] { new Vector2(1.5f, 1f), new Vector2(1f, 1.5f) };
    }

    public void InitialPlayerComponent()
    {
        animator = GetComponentInChildren<Animator>();
        rigid = GetComponent<Rigidbody2D>();
    }
}
