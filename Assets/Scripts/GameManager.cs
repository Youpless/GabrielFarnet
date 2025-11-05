using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private int totalCubesToCapture = 6;

    [Header("Key System")]
    private int currentKeys = 0;

    [Header("Game State")]
    private int cubesCaptured = 0;
    private GameState currentState = GameState.MainMenu;

    public int CubesCaptured => cubesCaptured;
    public int TotalCubesToCapture => totalCubesToCapture;
    public int CurrentKeys => currentKeys;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartGame()
    {
        cubesCaptured = 0;
        currentKeys = 0;
        currentState = GameState.Playing;

        Time.timeScale = 1f;
        UIManager.Instance.ShowGameUI();

        Debug.Log("Jeu démarré! Capturez tous les cubes pour gagner!");
    }

    public void OnCubeCaptured(string cubeType, int scoreValue)
    {
        cubesCaptured++;

        ScoreManager.Instance.AddScore(scoreValue);

        Debug.Log($"{cubeType} capturé! ({cubesCaptured}/{totalCubesToCapture})");

        UIManager.Instance.UpdateProgressUI();

        if (cubesCaptured >= totalCubesToCapture)
        {
            Victory();
        }
    }

    public void OnCubeFailed(int damage)
    {
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.TakeDamage(damage);
        }
    }

    public void AddKey()
    {
        currentKeys++;
        UIManager.Instance.UpdateKeysUI();
        Debug.Log($"Clés possédées: {currentKeys}");
    }

    public void UseKey(int amount)
    {
        currentKeys -= amount;
        UIManager.Instance.UpdateKeysUI();
        Debug.Log($"Clés utilisées: {amount}. Clés restantes: {currentKeys}");
    }

    private void Victory()
    {
        currentState = GameState.Victory;
        Time.timeScale = 0f;
        UIManager.Instance.ShowVictoryScreen();
        Debug.Log("VICTOIRE! Tous les cubes ont été capturés!");
    }

    public void GameOver()
    {
        currentState = GameState.Defeat;
        Time.timeScale = 0f;
        UIManager.Instance.ShowDefeatScreen();
        Debug.Log("DÉFAITE!");
    }

    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
            UIManager.Instance.ShowPauseMenu();
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
            UIManager.Instance.ShowGameUI();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        StartGame();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        currentState = GameState.MainMenu;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        UIManager.Instance.ShowMainMenu();
    }

    public void QuitGame()
    {
        Debug.Log("Quitter le jeu");
        Application.Quit();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }
}

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    Victory,
    Defeat
}
