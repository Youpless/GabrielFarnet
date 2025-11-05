using UnityEngine;

public class FleeingCube : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float rotationSpeed = 3f;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float minFleeDistance = 12f;

    [Header("Collision Settings")]
    [SerializeField] private float wallAvoidanceDistance = 2f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Stuck Detection")]
    [SerializeField] private float stuckCheckInterval = 0.5f;
    [SerializeField] private float minMovementThreshold = 0.1f;
    [SerializeField] private float unstuckForce = 3f;

    [Header("Capture Settings")]
    [SerializeField] private float captureDistance = 1.5f;
    [SerializeField] private int scoreValue = 150;

    [Header("Visual Settings")]
    [SerializeField] private Material fleeingMaterial;
    [SerializeField] private Color fleeingColor = Color.cyan;
    [SerializeField] private Color capturedColor = Color.green;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip captureSound;

    [Header("Particles")]
    [SerializeField] private ParticleSystem captureParticles;

    private Transform player;
    private Rigidbody rb;
    private MeshRenderer meshRenderer;
    private bool isActive = true;
    private bool isCaptured = false;

    private Vector3 lastPosition;
    private float stuckTimer = 0f;
    private bool isStuck = false;
    private Vector3 unstuckDirection;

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

        if (meshRenderer != null)
        {
            if (fleeingMaterial != null)
            {
                meshRenderer.material = fleeingMaterial;
            }
            meshRenderer.material.color = fleeingColor;
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", fleeingColor * 1.5f);
        }

        lastPosition = transform.position;
    }

    private void Update()
    {
        if (!isActive || isCaptured || player == null || PlayerHealth.Instance.IsDead())
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= captureDistance)
        {
            CaptureCube();
        }
        else if (distanceToPlayer <= detectionRange)
        {
            CheckIfStuck();
            FleeFromPlayer();
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            isStuck = false;
        }
    }

    private void CheckIfStuck()
    {
        stuckTimer += Time.deltaTime;

        if (stuckTimer >= stuckCheckInterval)
        {
            float distanceMoved = Vector3.Distance(transform.position, lastPosition);

            if (distanceMoved < minMovementThreshold && rb.linearVelocity.magnitude > 0.1f)
            {
                if (!isStuck)
                {
                    isStuck = true;
                    FindUnstuckDirection();
                }
            }
            else
            {
                isStuck = false;
            }

            lastPosition = transform.position;
            stuckTimer = 0f;
        }
    }

    private void FindUnstuckDirection()
    {
        Vector3 playerDirection = (player.position - transform.position).normalized;
        playerDirection.y = 0;

        Vector3[] escapeDirections = new Vector3[]
        {
            Vector3.Cross(playerDirection, Vector3.up).normalized,
            -Vector3.Cross(playerDirection, Vector3.up).normalized,
            Quaternion.Euler(0, 60, 0) * -playerDirection,
            Quaternion.Euler(0, -60, 0) * -playerDirection,
            Quaternion.Euler(0, 120, 0) * -playerDirection,
            Quaternion.Euler(0, -120, 0) * -playerDirection
        };

        foreach (Vector3 direction in escapeDirections)
        {
            if (!CheckWallInDirection(direction))
            {
                unstuckDirection = direction;
                return;
            }
        }

        unstuckDirection = -playerDirection;
    }

    private void FleeFromPlayer()
    {
        float currentDistance = Vector3.Distance(transform.position, player.position);

        if (currentDistance < minFleeDistance)
        {
            Vector3 fleeDirection;

            if (isStuck)
            {
                fleeDirection = unstuckDirection;
            }
            else
            {
                fleeDirection = (transform.position - player.position).normalized;
                fleeDirection.y = 0;

                if (CheckWallInDirection(fleeDirection))
                {
                    fleeDirection = GetAlternativeDirection(fleeDirection);
                }
            }

            Quaternion targetRotation = Quaternion.LookRotation(fleeDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            float speedMultiplier = isStuck ? unstuckForce : 1f;
            rb.linearVelocity = fleeDirection * moveSpeed * speedMultiplier;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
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
            Quaternion.Euler(0, 45, 0) * originalDirection,
            Quaternion.Euler(0, -45, 0) * originalDirection,
            Quaternion.Euler(0, 90, 0) * originalDirection,
            Quaternion.Euler(0, -90, 0) * originalDirection,
            Quaternion.Euler(0, 135, 0) * originalDirection,
            Quaternion.Euler(0, -135, 0) * originalDirection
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

    private void CaptureCube()
    {
        isCaptured = true;
        isActive = false;

        rb.linearVelocity = Vector3.zero;

        if (meshRenderer != null)
        {
            meshRenderer.material.color = capturedColor;
            meshRenderer.material.SetColor("_EmissionColor", capturedColor * 2f);
        }

        if (captureParticles != null)
        {
            Instantiate(captureParticles, transform.position, Quaternion.identity);
        }

        if (captureSound != null)
        {
            AudioSource.PlayClipAtPoint(captureSound, transform.position);
        }

        GameManager.Instance.OnCubeCaptured("Cube fuyant", scoreValue);

        UIManager.Instance.ShowSequenceHint("Cube fuyant capturé!");

        Destroy(gameObject, 0.3f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minFleeDistance);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, captureDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * wallAvoidanceDistance);

        if (isStuck && Application.isPlaying)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(transform.position, unstuckDirection * 3f);
        }
    }
}
