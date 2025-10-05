using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    [SerializeField] private float jumpForce = 20;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayerMask;
    
    private bool isFacingRight = false;
    private bool isGrounded;
    private bool isDead = false;

    private Rigidbody2D rb;

    private Vector2 movement;

    private Animator animator;
    private SpriteRenderer sr;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }
    float playerX, playerY;
    void Update()
    {
        if (isDead) Destroy(gameObject);
        
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
        
        movement.x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(movement.x * speed, rb.velocity.y);
        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        
        HandleFlip();
        animator.SetBool("isMove", movement.x != 0);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isDead", isDead);
    }

    // private void FixedUpdate()
    // {
    //     playerX = transform.position.x;
    //     playerY = transform.position.y;
    //     Debug.Log("playerX: " + playerX + " playerY: " + playerY);
    // }
    private void Flip()
    {
        isFacingRight = !isFacingRight;
        sr.flipX = !sr.flipX;
    }
    private void HandleFlip()
    {
        if (movement.x > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (movement.x < 0 && isFacingRight)
        {
            Flip();
        }
    }
    
    public void Die()
    {
        if (isDead) return;
        
        isDead = true;
        rb.velocity = Vector2.zero;
        
        Debug.Log("Player died!");

    }
    
    // Vẽ ground check radius trong Scene view để debug
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
