using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    float movementX;
    float movementY;
    bool isGrounded;
    [SerializeField] float speed = 5.0f;
    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer spriteRenderer;
    int score = 0;
    int numAirJumps = 0;
    [SerializeField] int maxAirJumps = 4;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        Debug.Log("Move called");
        Vector2 v = value.Get<Vector2>();

        movementX = v.x;
        movementY = v.y;

        // Debug.Log(movementX);
        // Debug.Log(movementY);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movementX * speed, rb.linearVelocity.y);
        if (!Mathf.Approximately(movementX, 0f))
        {
            animator.SetBool("isRunning", true);
            spriteRenderer.flipX = movementX < 0;
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        if (isGrounded && movementY > 0)
        {
            rb.AddForce(new Vector2(0, 100));
            animator.SetBool("isJumping", true);
        }
        else if (movementY > 0 && numAirJumps > 0 && rb.linearVelocity.y < 0)
        {
            rb.AddForce(new Vector2(0, 300));
            numAirJumps--;
            animator.SetBool("isJumping", true);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("trigger occurred");
        if (collision.gameObject.CompareTag("Collectible"))
        {
            score ++;
            //collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision occurred");
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            numAirJumps = maxAirJumps;
            animator.SetBool("isJumping", false);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
