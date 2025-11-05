using UnityEngine;
using System.Collections;

public class TargetCube : MonoBehaviour
{
    [Header("Cube Settings")]
    [SerializeField] private CubeLevel cubeLevel = CubeLevel.Level1;
    [SerializeField] private float level2Timer = 15f;
    [SerializeField] private int scoreValue = 100;

    [Header("Sequence Settings")]
    [Tooltip("Ce cube déclenche-t-il une séquence de couleurs?")]
    [SerializeField] private bool triggersColorSequence = true;
    [Tooltip("La séquence s'affiche-t-elle sur le cube ou en fumées?")]
    [SerializeField] private bool sequenceOnCube = false;

    [Header("Level 2 Spawn Settings")]
    [SerializeField] private GameObject level2CubePrefab;
    [SerializeField] private Transform level2SpawnPoint;
    [Tooltip("Utilisé seulement si Level2SpawnPoint n'est pas assigné")]
    [SerializeField] private Vector3 level2SpawnOffset = Vector3.up * 2f;

    [Header("Visual Feedback")]
    [SerializeField] private Material level1Material;
    [SerializeField] private Material level2Material;
    [SerializeField] private ParticleSystem captureParticles;

    [Header("Audio")]
    [SerializeField] private AudioClip captureSound;

    private GameObject spawnedLevel2Cube;
    private GameObject originalLevel1Cube;
    private bool isLevel2Active = false;
    private MeshRenderer meshRenderer;
    private CubeColorSequence colorSequence;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        colorSequence = GetComponent<CubeColorSequence>();
        UpdateVisuals();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (cubeLevel == CubeLevel.Level1)
            {
                OnLevel1Hit();
            }
            else if (cubeLevel == CubeLevel.Level2)
            {
                OnLevel2Hit();
            }
        }
    }

    private void OnLevel1Hit()
    {
        if (triggersColorSequence)
        {
            if (ColorSequenceManager.Instance.IsSequenceActive)
            {
                UIManager.Instance.ShowSequenceHint("Terminez d'abord la séquence en cours!");
                return;
            }

            if (sequenceOnCube && colorSequence != null)
            {
                colorSequence.StartSequenceDisplay();
            }
            else
            {
                ColorSequenceManager.Instance.StartNewSequence(transform.position, this);
            }
        }
        else
        {
            CompleteCube();
        }
    }

    public void OnSequenceCompleted()
    {
        CompleteCube();
    }

    private void CompleteCube()
    {
        gameObject.SetActive(false);
        SpawnLevel2Cube();
    }

    private void SpawnLevel2Cube()
    {
        Vector3 spawnPosition;

        if (level2SpawnPoint != null)
        {
            spawnPosition = level2SpawnPoint.position;
        }
        else
        {
            spawnPosition = transform.position + level2SpawnOffset;
        }

        if (level2CubePrefab != null)
        {
            spawnedLevel2Cube = Instantiate(level2CubePrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            spawnedLevel2Cube = Instantiate(gameObject, spawnPosition, Quaternion.identity);
        }

        spawnedLevel2Cube.SetActive(true);

        TargetCube level2Script = spawnedLevel2Cube.GetComponent<TargetCube>();
        if (level2Script != null)
        {
            level2Script.SetAsLevel2(gameObject, level2Timer);
        }
    }

    public void SetAsLevel2(GameObject level1Cube, float timer)
    {
        cubeLevel = CubeLevel.Level2;
        originalLevel1Cube = level1Cube;
        level2Timer = timer;
        isLevel2Active = true;
        UpdateVisuals();

        StartCoroutine(Level2TimerCoroutine());
    }

    private void OnLevel2Hit()
    {
        if (isLevel2Active)
        {
            StopAllCoroutines();
            isLevel2Active = false;

            if (captureParticles != null)
            {
                Instantiate(captureParticles, transform.position, Quaternion.identity);
            }

            if (captureSound != null)
            {
                AudioSource.PlayClipAtPoint(captureSound, transform.position);
            }

            GameManager.Instance.OnCubeCaptured("Cube niveau 2", scoreValue);
            UIManager.Instance.ShowSequenceHint("Cube capturé!");

            Destroy(gameObject);
        }
    }

    private IEnumerator Level2TimerCoroutine()
    {
        float timeRemaining = level2Timer;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            yield return null;
        }

        OnLevel2Failed();
    }

    private void OnLevel2Failed()
    {
        isLevel2Active = false;
        GameManager.Instance.OnCubeFailed(20);

        if (originalLevel1Cube != null)
        {
            originalLevel1Cube.SetActive(true);
        }

        Destroy(gameObject);
    }

    private void UpdateVisuals()
    {
        if (meshRenderer != null)
        {
            if (cubeLevel == CubeLevel.Level1 && level1Material != null)
            {
                meshRenderer.material = level1Material;
            }
            else if (cubeLevel == CubeLevel.Level2 && level2Material != null)
            {
                meshRenderer.material = level2Material;
            }
        }

        if (cubeLevel == CubeLevel.Level2)
        {
            transform.localScale = Vector3.one * 1.5f;
        }
    }
}

public enum CubeLevel
{
    Level1,
    Level2
}
