using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private int healAmount = 25;
    [SerializeField] private float rotationSpeed = 50f;

    [Header("Visual Settings")]
    [SerializeField] private Color healthColor = Color.green;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnTime = 30f;

    private MeshRenderer meshRenderer;
    private Collider pickupCollider;
    private Vector3 originalPosition;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        pickupCollider = GetComponent<Collider>();
        originalPosition = transform.position;

        if (meshRenderer != null)
        {
            meshRenderer.material.color = healthColor;
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", healthColor * 2f);
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        float bobHeight = Mathf.Sin(Time.time * 2f) * 0.2f;
        transform.position = originalPosition + Vector3.up * bobHeight;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Heal(healAmount);

                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                UIManager.Instance.ShowSequenceHint($"+{healAmount} Vie!");

                StartCoroutine(RespawnCoroutine());
            }
        }
    }

    private System.Collections.IEnumerator RespawnCoroutine()
    {
        meshRenderer.enabled = false;
        pickupCollider.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        transform.position = originalPosition;
        meshRenderer.enabled = true;
        pickupCollider.enabled = true;
    }
}
