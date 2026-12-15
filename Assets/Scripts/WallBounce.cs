using NUnit.Framework.Internal;
using UnityEngine;

public class WallBounce : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    private Vector2 inNormal;
    private Vector2 lastVelocity;

    private Collider2D wallCollision;

    private float bounceSpd;


    //check velocity + or -
    //remove bounce, write new bounce logic
    //toggle if detect wall -> turn on bounce if not turn off bounce
    //if y velocity + -> bounce up with what angle
    //if - -> ?
    //bounce angle should be mirror to the jumpAngle -> use reflect

    private void Start()
    {
        lastVelocity = rb.linearVelocity;
    }

    private void Update()
    {


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        inNormal = collision.GetContact(0).normal;

        Vector2 bounceDirection = Vector2.Reflect(lastVelocity.normalized, inNormal);

        //reflect out
        rb.linearVelocity = bounceDirection * bounceSpd;
    }


}
