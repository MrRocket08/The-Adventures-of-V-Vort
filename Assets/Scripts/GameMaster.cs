using UnityEngine;
using System.Collections.Generic;

public class GameMaster : MonoBehaviour
{
    public int difficulty = 1;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject[] consumablePrefabs;
    [SerializeField] private int upgradesPerWave = 3;
    [SerializeField] private Vector2 enemySpawnPosition = Vector2.zero;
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
        maxPoints = points = waveNumber * waveNumber * difficulty;
        int tries = 0;

        while (points > 0 && tries < 3)
        {
            GameObject enemy = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Length)];
            int rating = (int) enemy.GetComponent<EnemyBrain>().Data.rating;
            if (rating > points || rating > Mathf.Max(spawnThreshold * maxPoints, 1)) {
                tries++;
                continue;
            }
            tries = 0;

            enemies.Add(Instantiate(enemy, enemySpawnPosition, Quaternion.identity));
            points -= rating;
        }
    }

    void SpawnUpgrades()
    {
        upgrades.Clear();
        float startX = -(upgradesPerWave - 1) * upgradeSpacing / 2f;
        for (int i = 0; i < upgradesPerWave; i++)
        {
            GameObject prefab = consumablePrefabs[Random.Range(0, consumablePrefabs.Length)];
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
