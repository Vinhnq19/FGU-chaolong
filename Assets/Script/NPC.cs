using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("NPC Settings")]
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int attackCount = 3;
    [SerializeField] private float attackDelay = 0.5f;

    [Header("Detection")]
    [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private Transform attackPoint;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayerMask;

    private Animator animator;
    private bool isAttacking = false;
    private bool playerInRange = false;
    private GameObject player;
    private float lastAttackTime;
    private int currentAttackCount = 0;
    private bool isGrounded;

    void Start()
    {
        animator = GetComponent<Animator>();

        // Tìm player trong scene
        player = GameObject.FindGameObjectWithTag("Player");

        if (attackPoint == null)
        {
            GameObject attackPointGO = new GameObject("AttackPoint");
            attackPointGO.transform.SetParent(transform);
            attackPointGO.transform.localPosition = Vector3.right;
            attackPoint = attackPointGO.transform;
        }
    }

    void Update()
    {
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
        if (playerInRange && !isAttacking && Time.time >= lastAttackTime + attackCooldown)
        {
            StartAttackSequence();
        }
        if(animator != null)
        animator.SetBool("isGrounded", isGrounded);
    }

    void StartAttackSequence()
    {
        if (isAttacking) return;

        StartCoroutine(AttackSequence());
    }

    IEnumerator AttackSequence()
    {
        isAttacking = true;
        currentAttackCount = 0;

        for (int i = 0; i < attackCount; i++)
        {
            currentAttackCount++;

            animator.SetTrigger("Attack");
            yield return new WaitForSeconds(attackDelay);

            if (!playerInRange)
            {
                break;
            }
        }


        isAttacking = false;
        lastAttackTime = Time.time;

        if (currentAttackCount >= attackCount && playerInRange)
        {
            KillPlayer();
        }
    }

    public void PerformAttack()
    {
        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, 0.5f, playerLayerMask);

        if (hitPlayer != null && hitPlayer.CompareTag("Player"))
        {
            Debug.Log($"NPC hit player! Attack {currentAttackCount}/{attackCount}");
            if (currentAttackCount >= attackCount)
            {
                KillPlayer();
            }
        }
    }

    void KillPlayer()
    {
        if (player != null)
        {
            Debug.Log("Player has been killed by NPC!");

            // Trigger player death animation
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.Die();
            }
        }
    }


    void OnDrawGizmosSelected()
    {
        // Attack point
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, 0.5f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.gameObject;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
