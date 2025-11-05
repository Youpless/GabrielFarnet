using UnityEngine;
using System.Collections;

public class SpeedBoost : MonoBehaviour
{
    [Header("Boost Settings")]
    [SerializeField] private float speedMultiplier = 2f;
    [SerializeField] private float boostDuration = 5f;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("Visual Settings")]
    [SerializeField] private Color boostColor = Color.yellow;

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
            meshRenderer.material.color = boostColor;
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", boostColor * 3f);
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        float bobHeight = Mathf.Sin(Time.time * 3f) * 0.3f;
        transform.position = originalPosition + Vector3.up * bobHeight;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMouvement playerMovement = other.GetComponent<PlayerMouvement>();

            if (playerMovement != null)
            {
                StartCoroutine(ApplySpeedBoost(playerMovement));

                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                StartCoroutine(RespawnCoroutine());
            }
        }
    }

    private IEnumerator ApplySpeedBoost(PlayerMouvement playerMovement)
    {
        playerMovement.ApplySpeedBoost(speedMultiplier);
        UIManager.Instance.ShowSequenceHint($"Vitesse x{speedMultiplier} pendant {boostDuration}s!");

        yield return new WaitForSeconds(boostDuration);

        playerMovement.RemoveSpeedBoost();
        UIManager.Instance.ShowSequenceHint("Boost de vitesse terminé!");
    }

    private IEnumerator RespawnCoroutine()
    {
        meshRenderer.enabled = false;
        pickupCollider.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        transform.position = originalPosition;
        meshRenderer.enabled = true;
        pickupCollider.enabled = true;
    }
}
