using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private float VerticalForce;
    public Joystick joystick;
    private float HorizontalMove = 0f;
    
    private bool FacingRight = false;
    public LevelsManager lm;
    public GameObject jumpButton;

    [Header("Player Move Settings")]
    [Range(0, 10f)] public float speed = 1f;
    [Range(0, 15f)] public float jumpForce = 0.5f;

    [Space]
    [Header("GroundCheck")]
    public bool isGrounded = false;
    [Range(-5f, 5f)] public float checkGroundOffsetY = -1.29f;
    [Range(0, 5f)] public float checkGroundRadius = 0.16f;

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float verticalMove = joystick.Vertical;
        
        if (isGrounded == true && verticalMove >= 0.5f)
        {
            rb.velocity = Vector2.up * jumpForce;
        }
        CheckGround();



        animator.SetFloat("HorizontalMove", Mathf.Abs(HorizontalMove));
        if(isGrounded == false)
        {
            animator.SetBool("Jumping", true);
        }
        else
        {
            animator.SetBool("Jumping", false);
        }

        if (HorizontalMove > 0 && FacingRight)
        {
            Flip();
        }
        else if (HorizontalMove < 0 && !FacingRight)
        {
            Flip();
        }
        
    }
    private void FixedUpdate()
    {
        HorizontalMove = joystick.Horizontal * speed;

        Vector2 targetVelocity = new Vector2(HorizontalMove * 1f, rb.velocity.y);
        rb.velocity = targetVelocity;

        
    }

    private void Flip()
    {
        FacingRight = !FacingRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
    private void CheckGround()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll
            (new Vector2(transform.position.x, transform.position.y + checkGroundOffsetY), checkGroundRadius);

        if (colliders.Length > 1)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.tag == "House")
        {
            Time.timeScale = 0f;
            lm.StartPanel.SetActive(false);
            lm.EndPanel.SetActive(true);


        }
        if(collision.gameObject.tag == "Enemy")
        {
            Time.timeScale = 0f;
            Destroy(gameObject);
            lm.Death();
        }


    }
}