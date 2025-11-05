using UnityEngine;

public class KeyCollectible : MonoBehaviour
{
    [Header("Key Settings")]
    [SerializeField] private int scoreValue = 200;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem collectParticles;
    [SerializeField] private AudioSource collectSound;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectKey();
        }
    }

    private void CollectKey()
    {
        GameManager.Instance.AddKey();
        ScoreManager.Instance.AddScore(scoreValue);

        if (collectParticles != null)
        {
            Instantiate(collectParticles, transform.position, Quaternion.identity);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound.clip, transform.position);
        }

        Debug.Log("Clé collectée!");
        Destroy(gameObject);
    }
}
