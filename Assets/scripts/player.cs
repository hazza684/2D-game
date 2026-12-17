using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class player : MonoBehaviour
{
    public int coins;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public int Health = 1;
    public Transform groundCheck;
    public float groundCheckRaduis = 0.2f;
    public LayerMask groundLayer;
    private Rigidbody2D rb;
    private bool isGrounded;

    public int ExtraJumpsValue = 1;
    private int ExtraJumps;
    private SpriteRenderer spriteRenderer;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ExtraJumps = ExtraJumpsValue;
        spriteRenderer = GetComponent<SpriteRenderer>();  
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (isGrounded)
        {
            ExtraJumps = ExtraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (ExtraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                ExtraJumps--;
            }
        }
      
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRaduis, groundLayer);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "damage") 
        {
            Health -= 1;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(blinkRed());

            if (Health <= 0) 
            {
                Die();
            }
        }
    }

    private IEnumerator blinkRed() 
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    private void Die() 
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("game scene");
    
    }
}

