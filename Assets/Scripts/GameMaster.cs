using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using System;

public class GameMaster : MonoBehaviour
{
    public int difficulty = 1;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject[] consumablePrefabs;
    [SerializeField] private int maxEnemies = 20;
    [SerializeField] private int upgradesPerWave = 3;
    [Header("Enemy Spawning")]
    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private float minSpawnDistance = 6f;
    [SerializeField] private Vector2 upgradeSpawnPosition = Vector2.zero;
    [SerializeField] private float upgradeSpacing = 2f;

    private readonly List<GameObject> enemies = new List<GameObject>();
    private readonly List<GameObject> upgrades = new List<GameObject>();
    private float spawnThreshold = 0.7f;
    private int waveNumber = 1;

    private enum State { SpawningWave, Fighting, ChoosingUpgrade }
    private State state = State.SpawningWave;

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.SpawningWave:
                SpawnWave();
                state = State.Fighting;
                break;

            case State.Fighting:
                if (AllDestroyed(enemies))
                {
                    SpawnUpgrades();
                    state = State.ChoosingUpgrade;
                }
                break;

            case State.ChoosingUpgrade:
                if (UpgradePickedUp())
                {
                    ClearRemainingUpgrades();
                    waveNumber++;
                    state = State.SpawningWave;
                }
                break;
        }
    }

    void SpawnWave()
    {
        enemies.Clear();
        int maxPoints, points;
        maxPoints = points = (int) Math.Pow(waveNumber, 3 / 2f) * difficulty;
        int tries = 0;

        // Each enemy takes one tile off this list, so no two share a tile
        List<Vector3> spawnPoints = GetSpawnPoints();

        while (points > 0 && tries < 3 && enemies.Count < maxEnemies && spawnPoints.Count > 0)
        {
            GameObject enemy = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Length)];
            int rating = (int) enemy.GetComponent<EnemyBrain>().Data.rating;
            if (rating > points || rating > Mathf.Max(spawnThreshold * maxPoints, 1)) {
                tries++;
                continue;
            }
            tries = 0;

            int index = UnityEngine.Random.Range(0, spawnPoints.Count);
            Vector3 spawnPos = spawnPoints[index];
            spawnPoints.RemoveAt(index);

            enemies.Add(Instantiate(enemy, spawnPos, Quaternion.identity));
            points -= rating;
        }

        if (enemies.Count == 0)
            Debug.LogWarning("GameMaster: no open tiles far enough from the player to spawn enemies.");
    }

    // Returns the world-space centers of every open tile (floor, no wall)
    // that is at least minSpawnDistance away from the player.
    List<Vector3> GetSpawnPoints()
    {
        List<Vector3> points = new List<Vector3>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector2 playerPos = player != null ? (Vector2) player.transform.position : Vector2.zero;

        floorTilemap.CompressBounds();
        foreach (Vector3Int cell in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (!floorTilemap.HasTile(cell)) continue;

            Vector3 world = floorTilemap.GetCellCenterWorld(cell);
            if (wallTilemap != null && wallTilemap.HasTile(wallTilemap.WorldToCell(world))) continue;
            if (Vector2.Distance(world, playerPos) < minSpawnDistance) continue;

            points.Add(world);
        }
        return points;
    }

    void SpawnUpgrades()
    {
        upgrades.Clear();
        float startX = -(upgradesPerWave - 1) * upgradeSpacing / 2f;
        for (int i = 0; i < upgradesPerWave; i++)
        {
            GameObject prefab = consumablePrefabs[UnityEngine.Random.Range(0, consumablePrefabs.Length)];
            Vector2 pos = upgradeSpawnPosition + new Vector2(startX + i * upgradeSpacing, 0);
            upgrades.Add(Instantiate(prefab, pos, Quaternion.identity));
        }
    }

    bool UpgradePickedUp()
    {
        foreach (GameObject upgrade in upgrades)
            if (upgrade == null) return true;
        return false;
    }

    void ClearRemainingUpgrades()
    {
        foreach (GameObject upgrade in upgrades)
            if (upgrade != null) Destroy(upgrade);
        upgrades.Clear();
    }

    bool AllDestroyed(List<GameObject> list)
    {
        foreach (GameObject entity in list)
            if (entity != null) return false;
        return true;
    }
}
