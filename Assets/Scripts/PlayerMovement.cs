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
    private float lastYpos;
    private float currentYpos;

    private float multiplier;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Camera camera;

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer sprite;

    private float direction;
    private bool canJump = true;
    private bool damageRange = false;

    private float pressStartTime;
    private float holdDuration;
    private float deltaY;
    public float maxFallHeight = 10f;
    private float jumpSpeed;

    private void Start()
    {

    }

    private void Update()
    {
        UpdateGroundCheck();
        jumpSpeed = rb.linearVelocity.y;

    }

    private void FixedUpdate()
    {
        //Handle Move in real time
        HandleMovement();

        //take damage animation (calculate by fall distance or fall time?)
        //if calculate by yVelocity when the player touch the ground -> 0
        animator.SetFloat("yVelocity", jumpSpeed);


        //Debug.Log("y velocity: " + jumpSpeed);
        //if (jumpSpeed < -maxFallHeight)
        //    Debug.Log(" fall down");
        //if (IsGrounded)
        //    Debug.Log(" stand");


        //if (jumpSpeed < -maxFallHeight)
        //{
        //    damageRange = true;
        //    Debug.Log($"in range and isGrounded: {IsGrounded}");
        //    Debug.Log(IsGrounded);

        //    if (IsGrounded)
        //    {
        //        animator.SetBool("takeDamage", true);
        //        Debug.Log(IsGrounded);
        //    }
        //}

    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    camera.transform.position = new Vector2(transform.position.x, 10f);
    //}
    private void HandleMovement()
    {
        if (IsGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded && canJump) //hold Space
        {
            pressStartTime = (float)context.startTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            canJump = false;

            //Debug.Log("press start time: " + pressStartTime);
            animator.SetBool("holdJump", true);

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
        holdDuration = (float)context.time - pressStartTime;
        //Debug.Log("held duration: " + holdDuration);

        float multiplier = Mathf.Clamp(holdDuration, minMultiplier, maxMultiplier); //clamp dung de goi han multiplier trong 1 khoang
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * multiplier);
        //Debug.Log("long jump");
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


        if (jumpSpeed < -maxFallHeight)
        {
            damageRange = true;
            //Debug.Log($"speed: {jumpSpeed} and isGrounded: {IsGrounded}");
            //Debug.Log(IsGrounded);
            Debug.Log(jumpSpeed);

            
        }
        if (damageRange == true)
            { 
                if (IsGrounded)
                {

                animator.SetBool("takeDamage", true);
                
                Debug.Log(IsGrounded + " landed");
                }
            }


        animator.SetBool("isIdle", IsGrounded);
        animator.SetBool("isJumping", !IsGrounded);
        return IsGrounded;
    }

    private bool IsGrounded { get; set; }

}
