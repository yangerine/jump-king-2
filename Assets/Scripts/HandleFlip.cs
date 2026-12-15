using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class HandleFlip : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;

    private Vector2 surfaceNormal;
    private Vector2 lastVelocity;
    [SerializeField] private bool isBounce;


    //toggle if detect wall -> turn on bounce if not turn off bounce
    private void Start()
    {
    }

    void Update()
    {
        lastVelocity = rb.linearVelocity;

        animator.SetBool("hitWall", WallCheck());
        Debug.Log(WallCheck());
    }

    public bool WallCheck()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, groundLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isBounce)
        {
            return;
        }
        //in this situation any collision would trigger this
        //need to change to wall specifically
        if (WallCheck())
        {
            surfaceNormal = collision.GetContact(0).normal;
            Debug.DrawLine(lastVelocity + Vector2.left, wallCheck.position + Vector3.left);
            //Debug.LogError("hitwall");

            Vector2 bounceDirection = Vector2.Reflect(lastVelocity, surfaceNormal);
            Debug.DrawLine(wallCheck.position + Vector3.right, lastVelocity + Vector2.right, Color.green);
            Debug.LogError("hit");
            //reflect out
            var velocity = bounceDirection * lastVelocity.magnitude;
            Debug.DrawLine(wallCheck.position, lastVelocity, Color.red);
            rb.linearVelocity = velocity;
            isBounce = false;
        }
        else
        {
            Debug.Log("does not hit");

        }

    }

}
