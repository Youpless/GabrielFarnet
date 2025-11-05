using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private int currentScore = 0;

    public int CurrentScore => currentScore;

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

    public void AddScore(int amount)
    {
        currentScore += amount;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScoreUI();
        }
        
        Debug.Log($"Score: {currentScore}");
    }

    public void ResetScore()
    {
        currentScore = 0;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScoreUI();
        }
    }
}
