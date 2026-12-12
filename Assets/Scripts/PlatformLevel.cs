using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
public class PlatformLevel : MonoBehaviour
{
    public Collider2D levelBounds;

    public MainEnemy enemy;

    public GameObject[] minionPool;
    public Transform minionContainer;
    public Transform[] spawnPoints;
    public MinionDisplay minionDisplay;

    public Transform enemyCameraPosition;

    public AudioClip music;

    public float timeToComplete;
    public int minMinions = 3;
    public int maxMinions = 5;

    public Enemy2DBehavior[] GenerateEnemies(int minAmount, int maxAmount)
    {
        List<Enemy2DBehavior> enemies = new List<Enemy2DBehavior>();
        List<Transform> currentSpawnPoints = spawnPoints.ToList();

        int amount = UnityEngine.Random.Range(minAmount, maxAmount);

        for(int i = 0; i < amount; i++)
        {
            if(currentSpawnPoints.Count <= 0) currentSpawnPoints = spawnPoints.ToList();
            int spawnPointIndex = UnityEngine.Random.Range(0,currentSpawnPoints.Count);
            
            GameObject enemy = Instantiate(minionPool[UnityEngine.Random.Range(0,minionPool.Length)], currentSpawnPoints[spawnPointIndex].position, Quaternion.identity, minionContainer);
            enemies.Add(enemy.GetComponent<Enemy2DBehavior>());

            currentSpawnPoints.RemoveAt(spawnPointIndex);
        }

        minionDisplay.SetMinions(enemies.ToArray());

        return enemies.ToArray();
    }

    public Enemy2DBehavior[] GenerateEnemies()
    {
        List<Enemy2DBehavior> enemies = new List<Enemy2DBehavior>();
        List<Transform> currentSpawnPoints = spawnPoints.ToList();

        int amount = UnityEngine.Random.Range(minMinions, maxMinions);

        for(int i = 0; i < amount; i++)
        {
            if(currentSpawnPoints.Count <= 0) currentSpawnPoints = spawnPoints.ToList();
            int spawnPointIndex = UnityEngine.Random.Range(0,currentSpawnPoints.Count);
            
            GameObject enemy = Instantiate(minionPool[UnityEngine.Random.Range(0,minionPool.Length)], currentSpawnPoints[spawnPointIndex].position, Quaternion.identity, minionContainer);
            enemies.Add(enemy.GetComponent<Enemy2DBehavior>());

            currentSpawnPoints.RemoveAt(spawnPointIndex);
        }

        minionDisplay.SetMinions(enemies.ToArray());

        return enemies.ToArray();
    }

    public void SetMinionDisplayActive(bool active)
    {
        minionDisplay.gameObject.SetActive(active);
    }
}
