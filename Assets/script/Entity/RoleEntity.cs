using System.Collections;
using UnityEngine;

public class RoleEntity : MonoBehaviour
{


    [Header("RoleBusy")]
    #region Busy
    protected bool busyForAttack;
    #endregion

    [Header("AttackDetails")]
    #region 
    protected Vector2[] attackMovement;
    #endregion

    [Header("CollisionCheck")]
    #region CollisionCheck
    protected GameObject wallCheck;
    protected GameObject groundCheck;
    protected float wallCheckDistence;
    protected float groundCheckDistence;
    #endregion

    [Header("LayerType")]
    #region LayerType
    protected LayerMask whatIsWall;
    protected LayerMask whatIsGround;
    #endregion

    protected Rigidbody2D rigid;
    protected Animator animator;
    protected int faceDir;
    protected bool isFaceRight;


    public void Awake()
    {
        
    }

    public void Start()
    {
        
    }

    public void Update()
    {
        
    }

    protected virtual void CallBusyForAttack()
    {
        StartCoroutine(BusyForAttack(0.15f));
    }

    protected virtual IEnumerator BusyForAttack(float _second)
    {
        busyForAttack = true;
        yield return new WaitForSeconds(_second);
        busyForAttack = false;
    }
}
