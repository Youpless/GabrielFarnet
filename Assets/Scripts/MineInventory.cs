using UnityEngine;

public class MineInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int maxMines = 10;
    [SerializeField] private int startingMines = 0;

    [Header("Placement Settings")]
    [SerializeField] private GameObject minePrefab;
    [SerializeField] private KeyCode placeKey = KeyCode.E;
    [SerializeField] private float placementDistance = 2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip placeSound;
    [SerializeField] private AudioClip noMinesSound;

    private int currentMines = 0;

    public int CurrentMines => currentMines;
    public int MaxMines => maxMines;

    private void Start()
    {
        currentMines = startingMines;
        UpdateMineUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(placeKey))
        {
            TryPlaceMine();
        }
    }

    public void AddMines(int amount)
    {
        currentMines = Mathf.Min(currentMines + amount, maxMines);
        UpdateMineUI();
        Debug.Log($"Mines ramassées! Total: {currentMines}/{maxMines}");
    }

    private void TryPlaceMine()
    {
        if (currentMines <= 0)
        {
            UIManager.Instance.ShowSequenceHint("Pas de mines!");
            
            if (audioSource != null && noMinesSound != null)
            {
                audioSource.PlayOneShot(noMinesSound);
            }
            return;
        }

        if (minePrefab == null)
        {
            Debug.LogWarning("Mine Prefab non assigné!");
            return;
        }

        Vector3 placementPosition = transform.position + transform.forward * placementDistance;

        RaycastHit hit;
        if (Physics.Raycast(placementPosition + Vector3.up * 2f, Vector3.down, out hit, 10f, groundLayer))
        {
            placementPosition = hit.point + Vector3.up * 0.5f;
        }

        GameObject mine = Instantiate(minePrefab, placementPosition, Quaternion.identity);

        currentMines--;
        UpdateMineUI();

        if (audioSource != null && placeSound != null)
        {
            audioSource.PlayOneShot(placeSound);
        }

        UIManager.Instance.ShowSequenceHint($"Mine posée! ({currentMines} restante(s))");

        Debug.Log($"Mine posée! Mines restantes: {currentMines}");
    }

    private void UpdateMineUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateMineUI(currentMines, maxMines);
        }
    }
}
