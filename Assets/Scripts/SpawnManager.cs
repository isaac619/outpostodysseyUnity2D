using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;
    public GameObject zombiePrefab;
    public int activeEnemies = 0;
    public float spawnDelay = 0.8f;
    public float xBorder, yBorder;
    

    void Awake()
    {
        Instance = this;
    }
    public enum spawnSide {
        // Top - 0 , Bottom - 1 , Left - 2 , Right - 3
        Top, Bottom, Left, Right
    }
    public void StartSpawning(int count, int round)
    {
        StartCoroutine(SpawnRoutine(count));
    }

    IEnumerator SpawnRoutine(int count)
    {
        for (int i = 0; i < count; i++)
        {
            // zombies only spawn in like a line around the edge of the map
            spawnSide spawnAtSide = (spawnSide)Random.Range(0,4);
            Vector2 spawnPos = new Vector2(0F,0F);
            float xRange;
            float yRange;
            switch (spawnAtSide) {
                case spawnSide.Top:
                    // range starts at 0 because we dont want zombies to spawn on the buy zone area
                    xRange = Random.Range(0, yBorder);
                    spawnPos = new(xRange, yBorder);
                    break;
                case spawnSide.Bottom:
                    xRange = Random.Range(-yBorder, yBorder);
                    spawnPos = new(xRange, -yBorder);
                    break;
                case spawnSide.Left:
                    // 22 for reason above 
                    yRange = Random.Range(-yBorder, 22);
                    spawnPos = new(-xBorder,yRange);
                    break;
                case spawnSide.Right:
                    yRange = Random.Range(-yBorder, yBorder);
                    spawnPos = new(xBorder, yRange);
                    break;
                default:
                    Debug.LogError("Invalid spawn side");
                    break;

            }


            Debug.Log($"Spawning enemy at {spawnPos}");
            Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
            activeEnemies++;
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    public void SpawnAt(Vector2 pos,GameObject Prefab)
    {
        Instantiate(Prefab, pos, Quaternion.identity);
    }
    public void NotifyEnemyDeath()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
    }
}
