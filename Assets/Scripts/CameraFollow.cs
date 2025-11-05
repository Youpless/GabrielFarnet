using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private bool lookAtTarget = true;

    [Header("Zoom Settings")]
    [SerializeField] private bool enableZoom = true;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 20f;

    [Header("Advanced Settings")]
    [SerializeField] private bool useFixedUpdate = false;

    private float currentDistance;
    private Vector3 currentOffset;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Caméra suit automatiquement le Player!");
            }
            else
            {
                Debug.LogWarning("Aucun Player trouvé! Assignez manuellement le Target.");
            }
        }

        currentDistance = maxDistance;
        Vector3 direction = offset.normalized;
        currentOffset = direction * currentDistance;

        if (target != null)
        {
            transform.position = target.position + currentOffset;
        }
    }

    private void Update()
    {
        if (enableZoom)
        {
            HandleZoom();
        }
    }

    private void LateUpdate()
    {
        if (!useFixedUpdate)
        {
            FollowTarget();
        }
    }

    private void FixedUpdate()
    {
        if (useFixedUpdate)
        {
            FollowTarget();
        }
    }

    private void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (scrollInput != 0f)
        {
            currentDistance -= scrollInput * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

            Vector3 direction = offset.normalized;
            currentOffset = direction * currentDistance;
        }
    }

    private void FollowTarget()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + currentOffset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        if (lookAtTarget)
        {
            transform.LookAt(target);
        }
    }
}
