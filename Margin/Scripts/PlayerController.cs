using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    Animator anim;

    [Header("Movement Details")]
    public float playerSpeed = 3.5f;
    float jumpForce = 12f;
    float xInput;
    bool facingRight = true;

    [Header("Collision details")]
    [SerializeField] float groundCheckDistance;
    [SerializeField] LayerMask whatIsGround;
    bool isGrounded;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleFlip();
        HandleCollision();
    }

    void HandleAnimations()
    {
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetBool("isGrounded",isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
            Jump();
    }

    void Jump()
    {
        if(isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
    }

    void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance,whatIsGround);
    }

    void HandleMovement()
    {
        rb.linearVelocity = new Vector2(xInput * playerSpeed, rb.linearVelocity.y);
    }

    void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && facingRight == false)
            Flip();
        else if (rb.linearVelocity.x < 0 && facingRight == true)
            Flip();
    }

    void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
    }
}
