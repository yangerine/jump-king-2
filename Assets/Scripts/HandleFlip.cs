using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class HandleFlip : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Animator animator;

    void Update()
    {
        animator.SetBool("hitWall", WallCheck());
    }
    public bool WallCheck()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, groundLayer);
    }


}
