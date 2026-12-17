using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class player : MonoBehaviour
{
    public int coins;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public int Health = 10;
    public Transform groundCheck;
    public float groundCheckRaduis = 0.2f;
    public LayerMask groundLayer;
    private Rigidbody2D rb;
    private bool isGrounded;
    private AudioSource AudioSource;
    public int ExtraJumpsValue = 1;
    private int ExtraJumps;
    private SpriteRenderer spriteRenderer;
    public AudioClip jumpClip;
    public AudioClip hurtClip;
    public float maxPitch = 1.1f;
    public float minPitch = 0.9f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ExtraJumps = ExtraJumpsValue;
        spriteRenderer = GetComponent<SpriteRenderer>();
        AudioSource = GetComponent<AudioSource>();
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
                PlaySFX(jumpClip);
            }
            else if (ExtraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                ExtraJumps--;
                PlaySFX(jumpClip);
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
            PlaySFX(hurtClip);
            Health -= 5;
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
    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        AudioSource.pitch = Random.Range(minPitch, maxPitch);
        AudioSource.PlayOneShot(audioClip, volume);
    }


}


