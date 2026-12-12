using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class HandleFlip : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("hitWall", WallCheck());
        Debug.Log(WallCheck());
        
        //add -gravity when hit wall while falling
    }
    private bool WallCheck()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, groundLayer);
    }
}
