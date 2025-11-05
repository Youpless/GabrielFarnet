using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameUIPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    [Header("Game UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI mineText;

    [Header("Sequence UI")]
    [SerializeField] private TextMeshProUGUI sequenceHintText;
    [SerializeField] private TextMeshProUGUI keysText;
    [SerializeField] private TextMeshProUGUI sequenceProgressText;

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

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        HideAllPanels();
        mainMenuPanel.SetActive(true);
    }

    public void ShowGameUI()
    {
        HideAllPanels();
        gameUIPanel.SetActive(true);
        UpdateAllUI();
    }

    public void ShowPauseMenu()
    {
        pauseMenuPanel.SetActive(true);
    }

    public void ShowVictoryScreen()
    {
        HideAllPanels();
        victoryPanel.SetActive(true);
    }

    public void ShowDefeatScreen()
    {
        HideAllPanels();
        defeatPanel.SetActive(true);
    }

    private void HideAllPanels()
    {
        mainMenuPanel.SetActive(false);
        gameUIPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
    }

    public void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {ScoreManager.Instance.CurrentScore}";
        }
    }

    public void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        if (healthText != null)
        {
            healthText.text = $"PV: {currentHealth}/{maxHealth}";
        }
    }

    public void UpdateProgressUI()
    {
        if (progressText != null)
        {
            progressText.text = $"Cubes capturés: {GameManager.Instance.CubesCaptured}/{GameManager.Instance.TotalCubesToCapture}";
        }
    }

    public void UpdateMineUI(int currentMines, int maxMines)
    {
        if (mineText != null)
        {
            mineText.text = $"Mines: {currentMines}/{maxMines}";
        }
    }

    public void UpdateAllUI()
    {
        UpdateScoreUI();
        UpdateProgressUI();
        
        if (PlayerHealth.Instance != null)
        {
            UpdateHealthUI(PlayerHealth.Instance.GetCurrentHealth(), PlayerHealth.Instance.GetMaxHealth());
        }
    }

    public void ShowSequenceHint(string hint)
    {
        if (sequenceHintText != null)
        {
            sequenceHintText.text = hint;
            StartCoroutine(HideHintAfterDelay(3f));
        }
    }

    private IEnumerator HideHintAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (sequenceHintText != null)
        {
            sequenceHintText.text = "";
        }
    }

    public void UpdateKeysUI()
    {
        if (keysText != null)
        {
            keysText.text = $"Clés: {GameManager.Instance.CurrentKeys}";
        }
    }

    public void UpdateSequenceProgress(int current, int total)
    {
        if (sequenceProgressText != null)
        {
            sequenceProgressText.text = $"Séquence: {current}/{total}";
        }
    }
}
