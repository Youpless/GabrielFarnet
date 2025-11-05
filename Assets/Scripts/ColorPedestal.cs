using UnityEngine;
using System.Collections;

public class ColorPedestal : MonoBehaviour
{
    [Header("Pedestal Settings")]
    [SerializeField] private ColorType pedestalColor;
    [SerializeField] private Material activeMaterial;
    [SerializeField] private Material inactiveMaterial;
    [SerializeField] private float activationDuration = 1f;

    [Header("Teleportation Settings")]
    [SerializeField] private float teleportDuration = 1f;
    [SerializeField] private ParticleSystem teleportParticles;

    [Header("Visual Feedback")]
    [SerializeField] private ParticleSystem activationParticles;
    [SerializeField] private AudioSource activationSound;

    private MeshRenderer meshRenderer;
    private bool isActivated = false;
    private float activationTimer = 0f;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        SetPedestalColor();
    }

    private void Update()
    {
        if (isActivated)
        {
            activationTimer -= Time.deltaTime;

            if (activationTimer <= 0)
            {
                Deactivate();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            Activate();
        }
    }

    private void Activate()
    {
        isActivated = true;
        activationTimer = activationDuration;

        if (meshRenderer != null && activeMaterial != null)
        {
            meshRenderer.material = activeMaterial;
        }

        if (activationParticles != null)
        {
            activationParticles.Play();
        }

        if (activationSound != null)
        {
            activationSound.Play();
        }

        ColorSequenceManager.Instance.RegisterPedestalInput(pedestalColor);

        Debug.Log($"Socle {pedestalColor} activé!");
    }

    private void Deactivate()
    {
        isActivated = false;

        if (meshRenderer != null && inactiveMaterial != null)
        {
            meshRenderer.material = inactiveMaterial;
        }
    }

    public void TeleportTo(Vector3 newPosition)
    {
        StartCoroutine(TeleportCoroutine(newPosition));
    }

    private IEnumerator TeleportCoroutine(Vector3 targetPosition)
    {
        if (teleportParticles != null)
        {
            teleportParticles.Play();
        }

        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < teleportDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / teleportDuration;

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.5f, Mathf.Sin(t * Mathf.PI));

            yield return null;
        }

        transform.position = targetPosition;
        transform.localScale = Vector3.one;

        if (teleportParticles != null)
        {
            teleportParticles.Play();
        }
    }

    private void SetPedestalColor()
    {
        Color targetColor = GetColorFromType(pedestalColor);

        if (inactiveMaterial != null)
        {
            inactiveMaterial.color = targetColor * 0.5f;
        }

        if (activeMaterial != null)
        {
            activeMaterial.color = targetColor;
            activeMaterial.SetColor("_EmissionColor", targetColor * 2f);
        }
    }

    private Color GetColorFromType(ColorType colorType)
    {
        switch (colorType)
        {
            case ColorType.Red:
                return Color.red;
            case ColorType.Blue:
                return Color.blue;
            case ColorType.Green:
                return Color.green;
            case ColorType.Yellow:
                return Color.yellow;
            default:
                return Color.white;
        }
    }
}
