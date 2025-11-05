using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyCubePrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float spawnInterval = 3f;

    [Header("Wave Settings")]
    [SerializeField] private bool autoSpawn = true;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private float nextSpawnTime = 0f;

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
        if (autoSpawn)
        {
            SpawnInitialWave();
        }
    }

    private void Update()
    {
        if (!autoSpawn)
            return;

        activeEnemies.RemoveAll(enemy => enemy == null);

        if (Time.time >= nextSpawnTime && activeEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnInitialWave()
    {
        int initialCount = Mathf.Min(3, maxEnemies);
        for (int i = 0; i < initialCount; i++)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyCubePrefab == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Enemy prefab ou spawn points manquants!");
            return;
        }

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(enemyCubePrefab, spawnPoint.position, Quaternion.identity);
        activeEnemies.Add(enemy);
    }

    public void DestroyOneEnemy()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);

        if (activeEnemies.Count > 0)
        {
            GameObject enemyToDestroy = activeEnemies[0];
            EnemyCube enemyScript = enemyToDestroy.GetComponent<EnemyCube>();
            
            if (enemyScript != null)
            {
                enemyScript.DestroyEnemy();
            }
            
            activeEnemies.RemoveAt(0);
            UIManager.Instance.ShowSequenceHint("Un cube ennemi a été détruit!");
        }
        else
        {
            UIManager.Instance.ShowSequenceHint("Tous les ennemis ont été détruits!");
        }
    }

    public int GetActiveEnemyCount()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }
}
