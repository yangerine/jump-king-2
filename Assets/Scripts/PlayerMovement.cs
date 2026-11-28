using System;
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

    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer sprite;

    private float direction;
    private bool canJump = true;

    private float pressStartTime;
    private float holdDuration;

    private void Start()
    {
        lastYpos = rb.transform.position.y;
    }

    private void Update()
    {
       currentYpos = rb.transform.position.y;
    }

    private void FixedUpdate()
    {
        //Handle Move in real time
        if ( IsGrounded() && canJump)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded() && canJump) //hold Space
        {
            pressStartTime = (float)context.startTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            canJump = false;

            Debug.Log("press start time: " + pressStartTime);

            animator.SetBool("canJump", true);
        }
        else if (context.canceled && IsGrounded() ) //release Space
        {
            canJump = true;
            holdDuration = (float)context.time - pressStartTime;
            Debug.Log("held duration: " + holdDuration);

            float multiplier = Mathf.Clamp(holdDuration, minMultiplier, maxMultiplier); //clamp dung de goi han multiplier trong 1 khoang
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * multiplier);
            Debug.Log("long jump");

            animator.SetBool("isJumping", true); //in air
            

            //set up animation khi fall
            float deltaY = currentYpos - lastYpos;
            if ( deltaY < 0)
            {
                animator.SetBool("isJumping", false);
                Debug.Log(deltaY);
            }
        }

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
            //set the bool to true so move animation is playing
            animator.SetBool("isMoving", true);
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
    private bool IsGrounded()
    {
        return Physics2D.OverlapCapsule(groundCheck.position, new Vector2(1f, 0.05f), CapsuleDirection2D.Horizontal, 0, groundLayer);
    }


}
