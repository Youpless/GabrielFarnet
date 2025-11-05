using UnityEngine;
using System.Collections;

public class EnemyCube : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float rotationSpeed = 3f;
    [SerializeField] private float detectionRange = 12f;

    [Header("Collision Settings")]
    [SerializeField] private float wallAvoidanceDistance = 2f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Attack Settings")]
    [SerializeField] private int damageAmount = 20;
    [SerializeField] private bool diesAfterAttack = true;
    [SerializeField] private float deathDelay = 0.1f;

    [Header("Visual Settings")]
    [SerializeField] private Material enemyMaterial;
    [SerializeField] private Color aggroColor = Color.red;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip deathSound;

    private Transform player;
    private Rigidbody rb;
    private MeshRenderer meshRenderer;
    private bool isActive = true;
    private bool hasAttacked = false;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        rb.useGravity = false;

        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null && enemyMaterial != null)
        {
            meshRenderer.material = enemyMaterial;
        }
    }

    private void Update()
    {
        if (!isActive || player == null || PlayerHealth.Instance.IsDead() || hasAttacked)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        if (CheckWallInDirection(direction))
        {
            direction = GetAlternativeDirection(direction);
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        rb.linearVelocity = direction * moveSpeed;

        if (meshRenderer != null)
        {
            meshRenderer.material.color = aggroColor;
        }
    }

    private bool CheckWallInDirection(Vector3 direction)
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, wallAvoidanceDistance, obstacleLayer))
        {
            return true;
        }
        return false;
    }

    private Vector3 GetAlternativeDirection(Vector3 originalDirection)
    {
        Vector3[] alternativeDirections = new Vector3[]
        {
            Quaternion.Euler(0, 30, 0) * originalDirection,
            Quaternion.Euler(0, -30, 0) * originalDirection,
            Quaternion.Euler(0, 60, 0) * originalDirection,
            Quaternion.Euler(0, -60, 0) * originalDirection,
            Quaternion.Euler(0, 90, 0) * originalDirection,
            Quaternion.Euler(0, -90, 0) * originalDirection
        };

        foreach (Vector3 dir in alternativeDirections)
        {
            if (!CheckWallInDirection(dir))
            {
                return dir;
            }
        }

        return originalDirection;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasAttacked && isActive)
        {
            if (PlayerHealth.Instance != null)
            {
                hasAttacked = true;

                PlayerHealth.Instance.TakeDamage(damageAmount);

                if (audioSource != null && attackSound != null)
                {
                    audioSource.PlayOneShot(attackSound);
                }

                if (diesAfterAttack)
                {
                    StartCoroutine(DieAfterAttackCoroutine());
                }
            }
        }
    }

    private IEnumerator DieAfterAttackCoroutine()
    {
        isActive = false;
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(deathDelay);

        DestroyEnemy();
    }

    public void DestroyEnemy()
    {
        isActive = false;
        rb.linearVelocity = Vector3.zero;

        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        ScoreManager.Instance.AddScore(50);

        Destroy(gameObject, 0.5f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.forward * wallAvoidanceDistance);
    }
}
