using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private SpawnPoint[] _spawnPoints;
    [SerializeField] private float _spawnInterval = 2f;
    
    private WaitForSeconds _wait;
    private int minIndex = 0;
    
    private void Start()
    {
        _wait = new WaitForSeconds(_spawnInterval);
        StartCoroutine(CreateEnemies());
    }
    
    private IEnumerator CreateEnemies()
    {
        while (enabled)
        {
            Spawn();
            yield return _wait;
        }
    }
    
    private void Spawn()
    {
        SpawnPoint spawnPoint = GetRandomSpawnPoint();
        
        Vector3 direction = spawnPoint.GetRandomDirection();
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
        
        Enemy enemy = Instantiate(_enemyPrefab, spawnPoint.GetPosition(), rotation);
        enemy.SetDirection(direction);
    }
    
    private SpawnPoint GetRandomSpawnPoint()
    {
        return _spawnPoints[Random.Range(minIndex, _spawnPoints.Length)];
    }
}
