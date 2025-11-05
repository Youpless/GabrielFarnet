using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum ColorType
{
    Red,
    Blue,
    Green,
    Yellow
}

public class ColorSequenceManager : MonoBehaviour
{
    public static ColorSequenceManager Instance { get; private set; }

    [Header("Sequence Settings")]
    [SerializeField] private int sequenceLength = 3;
    [SerializeField] private float smokeDisplayDuration = 2f;
    [SerializeField] private float delayBetweenSmokes = 1f;

    [Header("Prefabs")]
    [SerializeField] private GameObject smokePrefab;
    [SerializeField] private GameObject keyPrefab;
    [SerializeField] private Transform keySpawnPoint;

    [Header("Pedestal Teleportation")]
    [SerializeField] private Transform[] zone2PedestalPositions;
    [SerializeField] private bool shouldTeleportPedestalsAfterFirstCube = true;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sequenceStartSound;
    [SerializeField] private AudioClip sequenceCompleteSound;
    [SerializeField] private AudioClip sequenceFailSound;
    [SerializeField] private AudioClip pedestalTeleportSound;

    private List<ColorType> currentSequence = new List<ColorType>();
    private List<ColorType> playerInput = new List<ColorType>();
    private bool isSequenceActive = false;
    private TargetCube currentActiveCube = null;
    private bool hasFirstCubeBeenCompleted = false;

    public bool IsSequenceActive => isSequenceActive;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartNewSequence(Vector3 spawnPosition, TargetCube sourceCube = null)
    {
        if (isSequenceActive)
        {
            Debug.LogWarning("Une séquence est déjà active!");
            return;
        }

        currentActiveCube = sourceCube;
        GenerateRandomSequence(sequenceLength);
        StartCoroutine(DisplaySequenceCoroutine(spawnPosition));
    }

    private void GenerateRandomSequence(int length)
    {
        currentSequence.Clear();
        ColorType[] availableColors = { ColorType.Red, ColorType.Blue, ColorType.Green, ColorType.Yellow };

        for (int i = 0; i < length; i++)
        {
            ColorType randomColor = availableColors[Random.Range(0, availableColors.Length)];
            currentSequence.Add(randomColor);
        }

        Debug.Log($"Séquence générée: {string.Join(", ", currentSequence)}");
    }

    private IEnumerator DisplaySequenceCoroutine(Vector3 basePosition)
    {
        isSequenceActive = true;
        playerInput.Clear();

        if (audioSource != null && sequenceStartSound != null)
        {
            audioSource.PlayOneShot(sequenceStartSound);
        }

        UIManager.Instance.ShowSequenceHint("Mémorisez la séquence de couleurs!");
        UIManager.Instance.UpdateSequenceProgress(0, currentSequence.Count);

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < currentSequence.Count; i++)
        {
            Vector3 smokePosition = basePosition + Vector3.up * (2f + i * 1.5f);
            SpawnColorSmoke(currentSequence[i], smokePosition);

            UIManager.Instance.UpdateSequenceProgress(i + 1, currentSequence.Count);

            yield return new WaitForSeconds(delayBetweenSmokes);
        }

        yield return new WaitForSeconds(smokeDisplayDuration);

        UIManager.Instance.ShowSequenceHint("Reproduisez la séquence sur les socles!");
        UIManager.Instance.UpdateSequenceProgress(0, currentSequence.Count);
    }

    private void SpawnColorSmoke(ColorType color, Vector3 position)
    {
        if (smokePrefab == null)
        {
            Debug.LogWarning("Smoke Prefab non assigné!");
            return;
        }

        GameObject smoke = Instantiate(smokePrefab, position, Quaternion.identity);
        ColorSmoke smokeScript = smoke.GetComponent<ColorSmoke>();

        if (smokeScript != null)
        {
            smokeScript.SetColor(color);
        }

        Destroy(smoke, smokeDisplayDuration + 1f);
    }

    public void RegisterPedestalInput(ColorType color)
    {
        if (!isSequenceActive)
        {
            Debug.LogWarning("Aucune séquence active!");
            return;
        }

        playerInput.Add(color);

        UIManager.Instance.UpdateSequenceProgress(playerInput.Count, currentSequence.Count);

        Debug.Log($"Socle activé: {color}. Progression: {playerInput.Count}/{currentSequence.Count}");

        if (playerInput.Count >= currentSequence.Count)
        {
            CheckSequence();
        }
    }

    private void CheckSequence()
    {
        bool isCorrect = true;

        if (playerInput.Count != currentSequence.Count)
        {
            isCorrect = false;
        }
        else
        {
            for (int i = 0; i < currentSequence.Count; i++)
            {
                if (playerInput[i] != currentSequence[i])
                {
                    isCorrect = false;
                    break;
                }
            }
        }

        if (isCorrect)
        {
            OnSequenceSuccess();
        }
        else
        {
            OnSequenceFail();
        }
    }

    private void OnSequenceSuccess()
    {
        if (audioSource != null && sequenceCompleteSound != null)
        {
            audioSource.PlayOneShot(sequenceCompleteSound);
        }

        UIManager.Instance.ShowSequenceHint("Séquence correcte!");

        if (currentActiveCube != null)
        {
            currentActiveCube.OnSequenceCompleted();
        }
        else
        {
            CubeColorSequence[] cubeSequences = Object.FindObjectsByType<CubeColorSequence>(FindObjectsSortMode.None);
            foreach (CubeColorSequence cubeSeq in cubeSequences)
            {
                TargetCube cube = cubeSeq.GetComponent<TargetCube>();
                if (cube != null)
                {
                    cube.OnSequenceCompleted();
                    break;
                }
            }
        }

        if (!hasFirstCubeBeenCompleted && shouldTeleportPedestalsAfterFirstCube)
        {
            hasFirstCubeBeenCompleted = true;
            TeleportPedestalsToZone2();
        }

        if (EnemySpawner.Instance != null && EnemySpawner.Instance.GetActiveEnemyCount() > 0)
        {
            EnemySpawner.Instance.DestroyOneEnemy();
        }

        if (keyPrefab != null && keySpawnPoint != null)
        {
            Instantiate(keyPrefab, keySpawnPoint.position, Quaternion.identity);
            UIManager.Instance.ShowSequenceHint("Une clé est apparue!");
        }

        isSequenceActive = false;
        playerInput.Clear();
        currentSequence.Clear();
        currentActiveCube = null;
    }

    private void TeleportPedestalsToZone2()
    {
        ColorPedestal[] pedestals = Object.FindObjectsByType<ColorPedestal>(FindObjectsSortMode.None);

        if (pedestals.Length == 0)
        {
            Debug.LogWarning("Aucun socle trouvé dans la scène!");
            return;
        }

        if (zone2PedestalPositions == null || zone2PedestalPositions.Length == 0)
        {
            Debug.LogWarning("Aucune position de téléportation définie pour la zone 2!");
            return;
        }

        if (audioSource != null && pedestalTeleportSound != null)
        {
            audioSource.PlayOneShot(pedestalTeleportSound);
        }

        UIManager.Instance.ShowSequenceHint("Les socles se téléportent vers la zone 2!");

        int pedestalCount = Mathf.Min(pedestals.Length, zone2PedestalPositions.Length);

        for (int i = 0; i < pedestalCount; i++)
        {
            if (zone2PedestalPositions[i] != null)
            {
                pedestals[i].TeleportTo(zone2PedestalPositions[i].position);
            }
        }

        Debug.Log($"{pedestalCount} socles téléportés vers la zone 2!");
    }

    private void OnSequenceFail()
    {
        if (audioSource != null && sequenceFailSound != null)
        {
            audioSource.PlayOneShot(sequenceFailSound);
        }

        UIManager.Instance.ShowSequenceHint("Séquence incorrecte! Réessayez.");
        playerInput.Clear();
        UIManager.Instance.UpdateSequenceProgress(0, currentSequence.Count);

        Debug.Log("Séquence incorrecte!");
    }

    public void SetCurrentSequence(List<ColorType> sequence)
    {
        currentSequence = new List<ColorType>(sequence);
        isSequenceActive = true;
        playerInput.Clear();

        Debug.Log($"Séquence définie: {string.Join(", ", currentSequence)}");
    }

    public void ClearPlayerInput()
    {
        playerInput.Clear();
        UIManager.Instance.UpdateSequenceProgress(0, currentSequence.Count);
    }

    public void ResetSequence()
    {
        isSequenceActive = false;
        currentSequence.Clear();
        playerInput.Clear();
        currentActiveCube = null;
        UIManager.Instance.UpdateSequenceProgress(0, 0);
    }
}
