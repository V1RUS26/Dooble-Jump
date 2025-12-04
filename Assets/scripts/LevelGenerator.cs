using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelGenerator : MonoBehaviour
{
    public GameObject platformPrefab;
    public int numberOfPlatforms = 400;
    public float levelWidth = 16f;      // ← Шире: легче попадать
    public float minY = 0.3f;          // ← БЛИЖЕ: 0.6-1.8, идеально под прыжок
    public float maxY = 1.3f;

    void Start()
    {
        Vector3 spawnPosition = Vector3.zero;

        // ПЕРВАЯ ПЛАТФОРМА ТОЧНО ПОД ИГРОКОМ
        spawnPosition.x = 0f;
        spawnPosition.y = 0f;
        Instantiate(platformPrefab, spawnPosition, Quaternion.identity);

        // Остальные
        for (int i = 1; i < numberOfPlatforms; i++)
        {
            spawnPosition.y += Random.Range(minY, maxY);
            spawnPosition.x = Random.Range(-levelWidth, levelWidth);
            Instantiate(platformPrefab, spawnPosition, Quaternion.identity);
        }
    }
}