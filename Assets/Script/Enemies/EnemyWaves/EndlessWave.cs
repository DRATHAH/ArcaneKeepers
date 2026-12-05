using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;
using TMPro;
using UnityEngine.Android;

[Serializable]
public class EnemyTier
{
    public List<GameObject> enemies;
    [Tooltip("Chance for each enemy to spawn (out of 100%)")]
    public List<float> spawnChance;
    public Vector2 spawnAmount;
    public float enemySpawnRate = 2;
}

public class EndlessWave : MonoBehaviour
{
    #region Singleton
    public static EndlessWave instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Endless Wave Manager found!");
            return;
        }

        instance = this;
    }
    #endregion

    public List<Vector3> spawnPoints = new List<Vector3>();
    public List<EnemyTier> enemyTiers = new List<EnemyTier>();
    [Tooltip("How many waves are required before the tier goes up")]
    public int waveTierIncrement = 3;
    public float waveDelay = 5;
    public TMP_Text waveText;
    public List<GameObject> levelObj = new List<GameObject>();

    int currentWave = 0;
    float spawnRate = 2;
    EnemyTier currentTier;
    int enemiesToSpawn = 0;
    int spawnedEnemiesNum = 0;
    List<GameObject> spawnedEnemies = new List<GameObject>();
    bool waveStarted = false;
    GameObject currentLevelObj;

    private void Start()
    {
        waveText.text = "Choose Your Map!";
        currentLevelObj = ObjectPool.pool.Create(levelObj[0], Vector3.zero, Quaternion.identity);
    }

    public void SetLevel(int level)
    {
        ObjectPool.pool.Destroy(currentLevelObj);
        currentLevelObj = ObjectPool.pool.Create(levelObj[level], Vector3.zero, Quaternion.identity);
    }

    public void BeginEndless()
    {
        waveText.text = "Prepare Your Defenses!";
        waveText.transform.GetComponent<Animator>().SetTrigger("waveStarted");
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(waveDelay);

        for (int i = 0; i < enemyTiers.Count; i++)
        {
            if (currentWave < i * waveTierIncrement)
            {
                currentTier = enemyTiers[i-1];
                break;
            }
        }
        spawnRate = currentTier.enemySpawnRate;
        currentWave++;
        waveStarted = true;
        waveText.text = "Wave " + currentWave;
        waveText.transform.GetComponent<Animator>().SetTrigger("waveStarted");
    }

    private void Update()
    {
        if (waveStarted)
        {
            Debug.Log("Update");
            spawnedEnemiesNum = 0;
            enemiesToSpawn = (int)UnityEngine.Random.Range(currentTier.spawnAmount.x, currentTier.spawnAmount.y);
            Wave();
            waveStarted = false;
        }

        if (!waveStarted && spawnedEnemiesNum >= enemiesToSpawn && spawnedEnemies.Count > 0)
        {
            bool completed = true;
            foreach(GameObject enemy in spawnedEnemies)
            {
                if (enemy.activeSelf == true)
                {
                    completed = false;
                }
            }

            if (completed)
            {
                spawnedEnemies.Clear();
                Debug.Log("completed");
                StartCoroutine(StartNextWave());
            }
        }
    }

    void Wave()
    {
        Debug.Log("Wave");
        GameObject enemyToSpawn = currentTier.enemies[0];
        // Get the percentage of all enemies' spawn chances
        float maxProb = 0;
        foreach (float percent in currentTier.spawnChance)
        {
            maxProb += percent;
        }

        float chance = UnityEngine.Random.Range(1f, maxProb);
        float currentProb = 0;
        for (int i = 0; i < currentTier.enemies.Count; i++)
        {
            currentProb += currentTier.spawnChance[i];
            if (chance <= currentProb)
            {
                enemyToSpawn = currentTier.enemies[i];
                break;
            }
        }
        int spawnNum = UnityEngine.Random.Range(0, spawnPoints.Count);
        StartCoroutine(SummonEnemy(enemyToSpawn, spawnPoints[spawnNum]));
    }

    IEnumerator SummonEnemy(GameObject enemy, Vector3 spawnPoint)
    {
        spawnedEnemies.Add(ObjectPool.pool.Create(enemy, spawnPoint, enemy.transform.rotation));

        spawnedEnemiesNum++;
        yield return new WaitForSeconds(spawnRate);

        if (spawnedEnemiesNum <= enemiesToSpawn)
        {
            Wave();
        }
    }

    public void EndGame()
    {
        int lootRolls = currentWave / waveTierIncrement;
        List<TowerEntry> lootList = new List<TowerEntry>();
        for (int i = 0; i < lootRolls; i++)
        {
            int r = UnityEngine.Random.Range(0, GameManager.instance.towerLoot.Count);
            TowerEntry chosenLoot = GameManager.instance.towerLoot[r];

            TowerEntry entry = new TowerEntry();
            entry.tower = chosenLoot.tower;
            int rarityMult = 1;
            if (entry.tower.rarity == Tower.TowerRarity.Rare)
            {
                rarityMult = 2;
            }
            else if (entry.tower.rarity == Tower.TowerRarity.Epic)
            {
                rarityMult = 4;
            }
            entry.amount = GameManager.instance.minTowerDrops;
            entry.amount = Mathf.Clamp(entry.amount / rarityMult, 1, GameManager.instance.minTowerDrops);
            lootList.Add(entry);
        }

        GameManager.instance.SetMatchReward(lootList);

        WinLossManager.instance.SetWinState(true);
    }
}
