using UnityEngine;

public class MinePickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private int minesAmount = 3;
    [SerializeField] private float rotationSpeed = 50f;

    [Header("Visual Settings")]
    [SerializeField] private Color mineColor = Color.red;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;

    [Header("Respawn Settings")]
    [SerializeField] private bool canRespawn = false;
    [SerializeField] private float respawnTime = 60f;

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
            meshRenderer.material.color = mineColor;
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", mineColor * 2f);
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
            MineInventory inventory = other.GetComponent<MineInventory>();
            
            if (inventory != null)
            {
                inventory.AddMines(minesAmount);

                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                UIManager.Instance.ShowSequenceHint($"+{minesAmount} Mine(s)!");

                if (canRespawn)
                {
                    StartCoroutine(RespawnCoroutine());
                }
                else
                {
                    Destroy(gameObject);
                }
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
