using UnityEngine;
using System.Collections;

public class Mine : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float armingDelay = 1f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private int explosionDamage = 100;
    [SerializeField] private float explosionForce = 500f;

    [Header("Visual Settings")]
    [SerializeField] private Material armedMaterial;
    [SerializeField] private Material unarmedMaterial;
    [SerializeField] private Color armedColor = Color.red;
    [SerializeField] private Color unarmedColor = Color.yellow;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip armingSound;
    [SerializeField] private AudioClip beepSound;
    [SerializeField] private AudioClip explosionSound;

    [Header("Particles")]
    [SerializeField] private ParticleSystem explosionParticles;
    [SerializeField] private ParticleSystem armingParticles;

    private MeshRenderer meshRenderer;
    private bool isArmed = false;
    private bool hasExploded = false;
    private float beepTimer = 0f;
    private float beepInterval = 1f;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        
        if (meshRenderer != null && unarmedMaterial != null)
        {
            meshRenderer.material = unarmedMaterial;
            meshRenderer.material.color = unarmedColor;
        }

        if (armingParticles != null)
        {
            armingParticles.Play();
        }

        StartCoroutine(ArmMineCoroutine());
    }

    private IEnumerator ArmMineCoroutine()
    {
        yield return new WaitForSeconds(armingDelay);

        isArmed = true;

        if (meshRenderer != null)
        {
            if (armedMaterial != null)
            {
                meshRenderer.material = armedMaterial;
            }
            meshRenderer.material.color = armedColor;
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", armedColor * 2f);
        }

        if (audioSource != null && armingSound != null)
        {
            audioSource.PlayOneShot(armingSound);
        }
    }

    private void Update()
    {
        if (!isArmed || hasExploded)
            return;

        beepTimer += Time.deltaTime;
        if (beepTimer >= beepInterval)
        {
            beepTimer = 0f;
            if (audioSource != null && beepSound != null)
            {
                audioSource.PlayOneShot(beepSound);
            }

            float scale = 1f + Mathf.Sin(Time.time * 10f) * 0.1f;
            transform.localScale = Vector3.one * scale;
        }

        CheckForEnemies();
    }

    private void CheckForEnemies()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius);

        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag("Enemy") || col.GetComponent<EnemyCube>() != null)
            {
                Explode();
                return;
            }
        }
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        if (explosionParticles != null)
        {
            Instantiate(explosionParticles, transform.position, Quaternion.identity);
        }

        if (audioSource != null && explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider col in hitColliders)
        {
            EnemyCube enemy = col.GetComponent<EnemyCube>();
            if (enemy != null)
            {
                enemy.DestroyEnemy();
                ScoreManager.Instance.AddScore(25);
            }

            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null && !col.CompareTag("Player"))
            {
                Vector3 explosionDirection = (col.transform.position - transform.position).normalized;
                rb.AddForce(explosionDirection * explosionForce);
            }
        }

        UIManager.Instance.ShowSequenceHint("BOOM! Mine explosée!");

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
