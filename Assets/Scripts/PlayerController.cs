using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("점프 횟수 설정")]
    public int maxJumps = 2;

    [Header("바닥 체크")]
    public Transform groundCheck;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("낙사 판정")]
    public float fallLimitY = -10f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private SpriteRenderer sr;
    private int jumpCount;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        // 충돌 토크로 캐릭터가 회전하면 groundCheck가 발밑을 벗어나 isGrounded가 영영 false로 고정될 수 있음
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);

        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            jumpCount = 0;
        }

        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
            Debug.Log("점프 실행! 현재 jumpCount: " + jumpCount);
        }

        if (moveInput > 0 && sr != null) sr.flipX = false;
        else if (moveInput < 0 && sr != null) sr.flipX = true;

        if (transform.position.y < fallLimitY && GameManager.Instance != null)
        {
            GameManager.Instance.PlayerHit();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }
    }

    public void ResetJumpCount()
    {
        jumpCount = 0;
    }
}