using UnityEngine;

public class WallBounce : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    private PhysicsMaterial2D material;
    private Vector2 jumpAngle;
    private Vector2 bounceAngle;
    private Vector2 bounceVelocity;

    private bool hitWall = false;

    //check velocity + or -
    //remove bounce, write new bounce logic
    //if y velocity + -> bounce up with what angle
    //if - -> ?
    //bounce angle should be mirror to the jumpAngle

    private void Start()
    {
        material = GetComponent<PhysicsMaterial2D>();
    }

    private void Update()
    {
        jumpAngle = new Vector2 (rb.linearVelocityX, rb.linearVelocityY);


        if (hitWall == true)
        {
            if (rb.linearVelocityX > 0)
            {
                material.bounciness = 3f;
            }
        }
    }
}
