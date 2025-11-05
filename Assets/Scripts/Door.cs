using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private int keysRequired = 1;
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private Vector3 openOffset = Vector3.up * 3f;
    [SerializeField] private float disappearDelay = 1f;

    [Header("Visual Feedback")]
    [SerializeField] private Material lockedMaterial;
    [SerializeField] private Material unlockedMaterial;
    [SerializeField] private ParticleSystem unlockParticles;
    [SerializeField] private AudioSource unlockSound;

    private bool isUnlocked = false;
    private bool isOpening = false;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;

        if (meshRenderer != null && lockedMaterial != null)
        {
            meshRenderer.material = lockedMaterial;
        }
    }

    private void Update()
    {
        if (isOpening)
        {
            transform.position = Vector3.Lerp(transform.position, openPosition, openSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, openPosition) < 0.1f)
            {
                isOpening = false;
                StartCoroutine(DisappearAfterDelay());
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isUnlocked)
        {
            TryUnlock();
        }
    }

    private void TryUnlock()
    {
        if (GameManager.Instance.CurrentKeys >= keysRequired)
        {
            UnlockDoor();
        }
        else
        {
            UIManager.Instance.ShowSequenceHint($"Il vous faut {keysRequired} clé(s) pour ouvrir cette porte!");
        }
    }

    private void UnlockDoor()
    {
        isUnlocked = true;
        isOpening = true;

        GameManager.Instance.UseKey(keysRequired);

        if (meshRenderer != null && unlockedMaterial != null)
        {
            meshRenderer.material = unlockedMaterial;
        }

        if (unlockParticles != null)
        {
            unlockParticles.Play();
        }

        if (unlockSound != null)
        {
            unlockSound.Play();
        }

        Debug.Log("Porte déverrouillée!");
    }

    private IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);

        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }

        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        Debug.Log("Porte disparue!");

        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
