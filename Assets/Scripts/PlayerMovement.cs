using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float maxMultiplier;
    [SerializeField] private float minMultiplier;
    [SerializeField] private float cameraDistance;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Camera camera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Collider2D upperCheck;
    [SerializeField] private Collider2D lowerCheck;

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer sprite;

    private float holdSpeed = 2;
    private float direction;

    private float pressStartTime;
    private float holdDuration;
    private float jumpHeight;
    public float maxFallHeight = 10f;

    private bool canJump = true;
    private bool damageRange = false;

    private void Start()
    {

    }

    private void Update()
    {
        Debug.DrawRay(transform.position, Vector2.right * 0.5f, Color.red);

        UpdateGroundCheck();
        UpdateWallCheck();
        jumpHeight = rb.linearVelocity.y;
    }

    private void FixedUpdate()
    {
        //Handle Move in real time
        HandleMovement();
        animator.SetFloat("yVelocity", jumpHeight);

    }

    //camera set up
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == upperCheck)
        {
            Debug.Log("cam up");
            camera.transform.position = new Vector3(camera.transform.position.x,
                                    camera.transform.position.y + cameraDistance, camera.transform.position.z);
        }
        else if (collision == lowerCheck)
        {
            Debug.Log("cam down");
            camera.transform.position = new Vector3(camera.transform.position.x,
                                    camera.transform.position.y - cameraDistance, camera.transform.position.z);
        }
    }


    private void HandleMovement()
    {
        if (IsGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        damageRange = false;
        if (context.performed && IsGrounded && canJump) //hold Space
        {
            pressStartTime = (float)context.startTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            canJump = false;

            //set animation
            animator.SetBool("holdJump", true);
            animator.SetBool("takeDamage", false);

        }
        else if (context.canceled && IsGrounded) //release Space
        {
            jumpForceMultiplier(context);

            animator.SetBool("holdJump", false);
        }
    }


    private void jumpForceMultiplier(InputAction.CallbackContext context)
    {
        canJump = true;
        holdDuration = ((float)context.time - pressStartTime) * holdSpeed;
        //Debug.Log("held duration: " + holdDuration);

        float multiplier = Mathf.Clamp(holdDuration, minMultiplier, maxMultiplier); //clamp dung de goi han multiplier trong 1 khoang
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * multiplier);
    }

    public void Move(InputAction.CallbackContext context)
    {
        //bien nay doc duoc value cua input khi an nut di chuyen duoc gan trong input action
        //tra lai gia tri float tu -1 den 1
        direction = context.ReadValue<Vector2>().x;
        MoveAnim();
    }

    private void MoveAnim()
    {
        if (direction != 0)
        {
            animator.SetBool("isMoving", true);
            animator.SetBool("takeDamage", false);
            damageRange = false;
            FlipSprite();
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }

    private void FlipSprite()
    {
        if (direction < 0)
        {
            sprite.flipX = true;
        }
        else if (direction > 0)
        {
            sprite.flipX = false;
        }
    }

    //isGrounded prevent infinite jumping and only jump once after the player touched the ground layer
    private bool UpdateGroundCheck()
    {
        IsGrounded = Physics2D.OverlapCapsule(groundCheck.position, new Vector2(1f, 0.05f), CapsuleDirection2D.Horizontal, 0, groundLayer);

        if (jumpHeight < -maxFallHeight)
            damageRange = true;

        if (damageRange == true)
        {
            if (IsGrounded)
            {
                animator.SetBool("takeDamage", true);
                animator.SetBool("holdJump", false);
            }
        }

        animator.SetBool("isIdle", IsGrounded);
        animator.SetBool("isJumping", !IsGrounded);
        return IsGrounded;
    }

    private bool UpdateWallCheck()
    {
        hitWall = Physics2D.Raycast( transform.position, Vector2.right, 0.5f, groundLayer );
        
        Debug.Log("hit wall: " + hitWall);
        return hitWall;
    }

    private bool IsGrounded { get; set; }
    private bool hitWall {  get; set; }

}
