
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager1 : MonoBehaviour
{
    [Header("Bat tat cac he thong")]
    public bool enableNormalEnemySpawn = true;
    public bool enableMeteor = false;
    public bool enableLightning = false;
    public bool enablePortal = false;

    [Header("Enemy Spawn")]
    public GameObject[] prefabsEnemy;
    private AudioSource audioSource;

    [Header("Sound")]
    public AudioClip meteorSound;
    public AudioClip lightningSound;
    public AudioClip portalSound;

    private float spawnInterval = 1f;
    private float waveDuration = 60f;

    private int currentIndex = 0;
    private float waveTimer = 0f;
    private float spawnTimer = 0f;

    public float RightX;
    public float LeftX;
    public float Y;
    public float Z;

    public AudioClip waveSound;

    private EnemyType[] spawnOrder =
    {
        EnemyType.Slime,
        EnemyType.Rat,
        EnemyType.FlyingEye,
        EnemyType.Mimic,
        EnemyType.Mushroom,
        EnemyType.Bat,
        EnemyType.Goblin,
        EnemyType.Skeleton
    };

    private EnemyLevelStats stats;

    private readonly List<GameObject> validEnemyPrefabs = new List<GameObject>();

    [Header("Meteor - Thien thach")]
    public GameObject meteorPrefab;
    public float meteorInterval = 8f;
    public float meteorSpeed = 8f;
    public float meteorAngle = 60f;
    public float meteorSpawnHeight = 8f;
    public float meteorRotationOffset = 0f;

    private float meteorTimer = 0f;

    [Header("Lightning - 3 tia set")]
    public GameObject lightningPrefab;
    public float lightningInterval = 12f;
    public int lightningCount = 3;
    public float lightningY = 0f;
    public float lightningZ = 0f;
    public float lightningMinSpacing = 2f;

    private float lightningTimer = 0f;

    [Header("Portal - Cong khong gian")]
    public GameObject portalPrefab;
    public Transform portalSpawnPoint;

    public float portalInterval = 60f;
    public int portalEnemyCount = 8;
    public float portalEnemySpawnInterval = 0.5f;
    public float portalEnemySpawnRadius = 1.5f;

    private float portalTimer = 0f;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        stats = FindFirstObjectByType<EnemyLevelStats>();

        CacheEnemyPrefabs();

        if (enableNormalEnemySpawn && spawnOrder.Length > 0)
        {
            SpawnEnemy(spawnOrder[currentIndex]);
        }
    }

    private void Update()
    {
        if (IsPaused()) return;

        if (enableNormalEnemySpawn)
        {
            UpdateNormalEnemySpawn();
        }

        if (enableMeteor)
        {
            meteorTimer += Time.deltaTime;

            if (meteorTimer >= meteorInterval)
            {
                meteorTimer = 0f;
                SpawnMeteor();
            }
        }

        if (enableLightning)
        {
            lightningTimer += Time.deltaTime;

            if (lightningTimer >= lightningInterval)
            {
                lightningTimer = 0f;
                SpawnLightning();
            }
        }

        if (enablePortal)
        {
            portalTimer += Time.deltaTime;

            if (portalTimer >= portalInterval)
            {
                portalTimer = 0f;
                SpawnPortal();
            }
        }
    }

    private bool IsPaused()
    {
        return ScreenManager.Instance != null && ScreenManager.Instance.pause;
    }

    private void UpdateNormalEnemySpawn()
    {
        if (currentIndex >= spawnOrder.Length) return;

        waveTimer += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (waveTimer >= waveDuration)
        {
            waveTimer = 0f;
            currentIndex++;

            if (audioSource != null && waveSound != null)
            {
                audioSource.PlayOneShot(waveSound, 1f);
            }

            if (currentIndex >= spawnOrder.Length) return;
        }

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemy(spawnOrder[currentIndex]);
        }
    }

    private void SpawnMeteor()
    {
        if (meteorPrefab == null) return;

        float minX = Mathf.Min(LeftX + 3f, RightX - 3f);
        float maxX = Mathf.Max(LeftX + 3f, RightX  - 3f);

        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPos = new Vector3(randomX, Y + meteorSpawnHeight, Z);

        float horizontalSign = Random.value < 0.5f ? -1f : 1f;

        float angleRad = meteorAngle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(horizontalSign * Mathf.Cos(angleRad), -Mathf.Sin(angleRad)).normalized;

        float rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject meteor = Instantiate(meteorPrefab, spawnPos, Quaternion.Euler(0f, 0f, rotation + meteorRotationOffset));
        if (SoundManager.Instance != null && meteorSound != null)
        {
            SoundManager.Instance.PlayGameplaySound(meteorSound, 1f);
        }

        Rigidbody2D meteorRb = meteor.GetComponentInChildren<Rigidbody2D>();

        if (meteorRb != null)
        {
            meteorRb.linearVelocity = direction * meteorSpeed;
        }
    }

    private void SpawnLightning()
    {
        if (lightningPrefab == null) return;

        List<float> usedPositions = new List<float>();

        float minX = Mathf.Min(LeftX, RightX);
        float maxX = Mathf.Max(LeftX, RightX);

        for (int i = 0; i < lightningCount; i++)
        {
            float randomX = GetRandomLightningX(minX, maxX, usedPositions);

            usedPositions.Add(randomX);

            Vector3 spawnPos = new Vector3(randomX, lightningY, lightningZ);

            GameObject tiaset = Instantiate(lightningPrefab, spawnPos, Quaternion.Euler(-90, 0, 0));
            if (SoundManager.Instance != null && lightningSound != null)
            {
                SoundManager.Instance.PlayGameplaySound(lightningSound, 1f);
            }
            Destroy(tiaset, 0.5f);
        }
    }

    private float GetRandomLightningX(float minX, float maxX, List<float> usedPositions)
    {
        float randomX = minX;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            randomX = Random.Range(minX, maxX);

            bool valid = true;

            foreach (float usedX in usedPositions)
            {
                if (Mathf.Abs(randomX - usedX) < lightningMinSpacing)
                {
                    valid = false;
                    break;
                }
            }

            if (valid) return randomX;
        }

        return Mathf.Lerp(minX, maxX, (usedPositions.Count + 1f) / (lightningCount + 1f));
    }

    private void SpawnPortal()
    {
        if (portalPrefab == null) return;

        Vector3 portalPosition;

        if (portalSpawnPoint != null)
        {
            portalPosition = portalSpawnPoint.position;
        }
        else
        {
            float minX = Mathf.Min(LeftX, RightX);
            float maxX = Mathf.Max(LeftX, RightX);

            portalPosition = new Vector3(Random.Range(minX, maxX), Y, Z);
        }

        GameObject portal = Instantiate(portalPrefab, portalPosition, Quaternion.identity);
        if (SoundManager.Instance != null && portalSound != null)
        {
            SoundManager.Instance.PlayGameplaySound(portalSound, 1f);
        }
        Destroy(portal, 10f);

        StartCoroutine(SpawnEnemiesFromPortal(portalPosition));
    }

    private IEnumerator SpawnEnemiesFromPortal(Vector3 position)
    {
        for (int i = 0; i < portalEnemyCount; i++)
        {
            if (i > 0)
            {
                float elapsed = 0f;

                while (elapsed < portalEnemySpawnInterval)
                {
                    if (!IsPaused())
                    {
                        elapsed += Time.deltaTime;
                    }
                    yield return null;
                }
            }

            if (validEnemyPrefabs.Count == 0)  yield break;

            int randomIndex = Random.Range(0, validEnemyPrefabs.Count);

            GameObject randomPrefab = validEnemyPrefabs[randomIndex];

            Vector3 spawnPos = position + new Vector3(Random.Range(-portalEnemySpawnRadius, portalEnemySpawnRadius), 0f, 0f);

            SpawnEnemyPrefab(randomPrefab, spawnPos);
        }
    }

    private void CacheEnemyPrefabs()
    {
        validEnemyPrefabs.Clear();

        if (prefabsEnemy == null) return;

        foreach (GameObject prefab in prefabsEnemy)
        {
            if (prefab == null) continue;

            EnemyThuong enemy = prefab.GetComponent<EnemyThuong>();

            if (enemy != null)
            {
                validEnemyPrefabs.Add(prefab);
            }
        }
    }

    private void SpawnEnemy(EnemyType type)
    {
        GameObject prefab = null;

        foreach (GameObject p in validEnemyPrefabs)
        {
            EnemyThuong e = p.GetComponent<EnemyThuong>();

            if (e != null && e.enemyType == type)
            {
                prefab = p;
                break;
            }
        }

        if (prefab == null) return;

        float minX = Mathf.Min(LeftX, RightX);
        float maxX = Mathf.Max(LeftX, RightX);

        Vector3 spawnPos = new Vector3( Random.Range(minX, maxX), Y, Z);

        SpawnEnemyPrefab(prefab, spawnPos);
    }

    private void SpawnEnemyPrefab(GameObject prefab, Vector3 spawnPos)
    {
        if (prefab == null) return;

        GameObject enemy = Instantiate( prefab, spawnPos, Quaternion.identity);

        EnemyThuong enemyScript = enemy.GetComponent<EnemyThuong>();

        if (enemyScript != null && stats != null)
        {
            Vector4 s = stats.GetStats(enemyScript.enemyType);

            enemyScript.HPenemy = s.x;
            enemyScript.ATKenemy = s.y;
            enemyScript.goldReward = s.z;
            enemyScript.diamondReward = s.w;
        }
    }
}
