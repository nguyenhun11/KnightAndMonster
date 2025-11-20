using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform groundCheck2;
    private Animator animator;
    bool isGrounded;
    private Rigidbody2D Rigidbody2D;
    private void Awake()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleJump();
        UpdateAnimation();        
    }
    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        Rigidbody2D.linearVelocity = new Vector2(moveInput * moveSpeed, Rigidbody2D.linearVelocity.y);
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer) || Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

    }
    private void HandleJump()
    {
        if ((Input.GetButtonDown("Jump")||Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            Rigidbody2D.linearVelocity = new Vector2(Rigidbody2D.linearVelocity.x, jumpForce);
        }
    }
    void UpdateAnimation()
    {
        bool isRun = Mathf.Abs(Rigidbody2D.linearVelocity.x) > 0;
        bool isJump = !Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        animator.SetBool("dangChay", isRun);
        animator.SetBool("dangNhay", isJump);
    }
    
}
