using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class HandleFlip : MonoBehaviour
{
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private bool isBounce;

    [SerializeField] private float incomingLength = 3f;
    [SerializeField] private float reflectionLength = 5f;
    [SerializeField] private float normalLength = 2f;
    [SerializeField] private float debugDuration = 5f;
    [SerializeField] private float bounceGravity;

    private float reflectForce = 2f;
    private float bounceHeight = 12f;

    void Update()
    {
        animator.SetBool("hitWall", WallCheck());
        //Debug.Log(WallCheck());
    }

    public bool WallCheck()
    {
        isBounce = true;
        //when bounce lower gravity
        //increase gravity to a point when fall
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision) //one collision?
    {
        if (!isBounce)
            return;
        
        isBounce = false;
        ContactPoint2D contact = collision.GetContact(0);

        Vector2 hitPoint = contact.point;
        Vector2 normal = contact.normal.normalized;

        // Incoming velocity
        Vector2 incoming = collision.relativeVelocity.normalized; //lay diem contact giua 2 colliders

        if (collision.relativeVelocity.sqrMagnitude < 0.0001f)
            return;

        // Calculate reflected direction
        Vector2 reflected = -Vector2.Reflect(incoming, normal);
        //Debug.LogError("hit");

        //rb.linearVelocity = reflected * reflectForce;
        rb.linearVelocity = new Vector2(reflected.x * reflectForce, reflected.y + bounceHeight);

        rb.gravityScale = bounceGravity;
        Debug.Log(rb.linearVelocity);
            
        //DebugDraw(hitPoint, normal, incoming, reflected);
    }

    private void DebugDraw(Vector2 hitPoint, Vector2 normal, Vector2 incoming, Vector2 reflected)
    {
        // Draw incoming direction (Red)
        Debug.DrawRay(
            hitPoint,
            incoming * incomingLength,
            Color.red,
            debugDuration
        );

        // Draw wall normal (Blue)
        Debug.DrawRay(
            hitPoint,
            normal * normalLength,
            Color.blue,
            debugDuration
        );

        // Draw reflected direction (Green)
        Debug.DrawRay(
            hitPoint,
            reflected * reflectionLength,
            Color.green,
            debugDuration
        );
    }
}
