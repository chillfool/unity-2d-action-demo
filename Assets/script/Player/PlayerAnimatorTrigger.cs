using UnityEngine;

public class PlayerAnimatorTrigger : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();

    void CallPlayPrimaryAttackTrigger()
    {
        player.CallPlayerPrimaryAttackTrigger();
    }

    void CallPlayAttackDashTrigger()
    {
        player.CallPlayerAttackDashTrigger();
    }
}
