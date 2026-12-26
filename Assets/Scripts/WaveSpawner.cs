﻿using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.AI; // NavMesh.SamplePosition için

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyType
    {
        public GameObject prefab;
        public float spawnInterval = 2f;
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave";
        public EnemyType cane;
        public EnemyType cake;
        public EnemyType doughnut;
    }

    [Header("Normal Waves")]
    public Wave[] waves;
    public float waveDuration = 120f;

    [Header("Boss Settings")]
    public GameObject candyKingPrefab;
    public Transform candyKingSpawnPoint;

    public Wave bossMinionWave;
    public float bossMinionDuration = 60f;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;
    public float minSpawnDistance = 12f; // keep new enemies away from the player

    [Header("Boss Dialogue UI")]
    public GameObject bossDialoguePanel;
    public TextMeshProUGUI bossDialogueText;
    public float bossDialogueDuration = 3f;

    [Header("Wave Timer UI")]
    public TextMeshProUGUI waveNameText;
    public TextMeshProUGUI waveTimerText;

    [Header("References")]
    public PlayerController playerController;

    [Header("NavMesh Spawn (Opsiyonel ama önerilir)")]
    public bool snapToNavMesh = true;
    public float navMeshMaxDistance = 5f;

    private Transform playerTransform;
    private int currentWaveIndex = -1;
    private bool waveRunning = false;
    private int waveId = 0; // so spawners of an old wave do not continue in the next one
    private GameObject currentBoss;
    private readonly List<GameObject> aliveEnemies = new List<GameObject>();

    private void UpdateWaveUI(string label, float timeLeft)
    {
        if (waveNameText != null) waveNameText.text = label;

        if (waveTimerText != null)
        {
            int total = Mathf.CeilToInt(timeLeft);
            int minutes = total / 60;
            int seconds = total % 60;
            waveTimerText.text = $"{minutes:0}:{seconds:00}";
        }
    }

    IEnumerator Start()
    {
        if (bossDialoguePanel != null) bossDialoguePanel.SetActive(false);

        // Spawn points yoksa otomatik bulmayı dene
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            GameObject spRoot = GameObject.Find("SpawnPoints");
            if (spRoot != null)
            {
                spawnPoints = spRoot.GetComponentsInChildren<Transform>();
            }
        }

        // Player referansını al
        if (playerController != null) playerTransform = playerController.transform;
        else
        {
            playerController = FindObjectOfType<PlayerController>();
            if (playerController != null) playerTransform = playerController.transform;
            else
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) playerTransform = p.transform;
            }
        }

        // Wait until Play is pressed
        while (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            yield return null;

        // İlk dalgayı başlat
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (waveRunning) return;

        currentWaveIndex++;

        // Normal waves bitti -> boss akışı
        if (waves == null || currentWaveIndex >= waves.Length)
        {
            StartCoroutine(BossSequence());
            return;
        }

        // Wave başlat
        StartCoroutine(RunWave(waves[currentWaveIndex]));
    }

    private IEnumerator RunWave(Wave wave)
    {
        waveRunning = true;
        waveId++;

        // Bu dalganın 3 enemy tipini spawn etmeye başla
        StartCoroutine(SpawnEnemyType(wave.cane));
        StartCoroutine(SpawnEnemyType(wave.cake));
        StartCoroutine(SpawnEnemyType(wave.doughnut));

        // ✅ Timer UI
        float timer = waveDuration;
        while (timer > 0f)
        {
            UpdateWaveUI(wave.waveName, timer);
            timer -= Time.deltaTime;
            yield return null;
        }
        UpdateWaveUI(wave.waveName, 0f);

        waveRunning = false;
        Debug.Log(wave.waveName + " finished!");

        yield return new WaitForSeconds(3f);
        StartNextWave();
    }

    // Random spawn point that is not next to the player (or the farthest one if all are close)
    private Vector3 PickSpawnPoint()
    {
        Vector3 farthest = spawnPoints[0].position;
        if (playerTransform == null) return spawnPoints[Random.Range(0, spawnPoints.Length)].position;

        float farthestDistance = -1f;
        Vector3 chosen = farthest;
        int safeCount = 0;

        foreach (Transform point in spawnPoints)
        {
            float distance = Vector3.Distance(point.position, playerTransform.position);
            if (distance > farthestDistance)
            {
                farthestDistance = distance;
                farthest = point.position;
            }

            if (distance >= minSpawnDistance)
            {
                safeCount++;
                if (Random.Range(0, safeCount) == 0) chosen = point.position;
            }
        }

        return safeCount > 0 ? chosen : farthest;
    }

    private IEnumerator SpawnEnemyType(EnemyType type)
    {
        if (type.prefab == null) yield break;
        if (spawnPoints == null || spawnPoints.Length == 0) yield break;

        int id = waveId;
        while (waveRunning && id == waveId)
        {
            Vector3 pos = PickSpawnPoint();
            Quaternion rot = Quaternion.identity;

            // NavMesh’e snap (klonlar mavi alanın dışına doğmasın)
            if (snapToNavMesh)
            {
                if (NavMesh.SamplePosition(pos, out NavMeshHit hit, navMeshMaxDistance, NavMesh.AllAreas))
                {
                    pos = hit.position;
                }
            }

            GameObject enemy = Instantiate(type.prefab, pos, rot);
            aliveEnemies.Add(enemy);

            // Enemy movement target ver (varsa)
            EnemyMovement em = enemy.GetComponent<EnemyMovement>();
            if (em != null)
            {
                if (playerTransform != null) em.SetTarget(playerTransform);
            }

            yield return new WaitForSeconds(type.spawnInterval);
        }
    }

    // Dialogue -> minions -> dialogue -> Candy King
    private IEnumerator BossSequence()
    {
        yield return StartCoroutine(ShowBossDialogue("Candy King: Now you made me mad! Minions, get him!"));

        yield return StartCoroutine(RunBossMinionPhase());

        yield return StartCoroutine(ShowBossDialogue("Candy King: I'll deal with you myself!"));

        SpawnBoss();
    }

    private IEnumerator ShowBossDialogue(string line)
    {
        if (bossDialoguePanel == null || bossDialogueText == null) yield break;

        bossDialogueText.text = line;
        bossDialoguePanel.SetActive(true);
        yield return new WaitForSeconds(bossDialogueDuration);
        bossDialoguePanel.SetActive(false);
    }

    private IEnumerator RunBossMinionPhase()
    {
        waveRunning = true;
        waveId++;

        // Boss minion wave spawn
        StartCoroutine(SpawnEnemyType(bossMinionWave.cane));
        StartCoroutine(SpawnEnemyType(bossMinionWave.cake));
        StartCoroutine(SpawnEnemyType(bossMinionWave.doughnut));

        // ✅ Timer UI
        float timer = bossMinionDuration;
        while (timer > 0f)
        {
            UpdateWaveUI("Boss Minions", timer);
            timer -= Time.deltaTime;
            yield return null;
        }

        waveRunning = false;

        // No more minions spawn now, but every enemy has to be defeated before the boss comes
        while (CountAliveEnemies() > 0)
        {
            if (waveTimerText != null) waveTimerText.text = CountAliveEnemies() + " left";
            yield return null;
        }

        if (waveTimerText != null) waveTimerText.text = "";
    }

    private int CountAliveEnemies()
    {
        aliveEnemies.RemoveAll(enemy => enemy == null);
        return aliveEnemies.Count;
    }

    private void SpawnBoss()
    {
        if (candyKingPrefab == null || candyKingSpawnPoint == null) return;

        // Do not drop the boss on top of the player
        Vector3 pos = candyKingSpawnPoint.position;
        if (playerTransform != null && spawnPoints != null && spawnPoints.Length > 0
            && Vector3.Distance(pos, playerTransform.position) < minSpawnDistance)
        {
            pos = PickSpawnPoint();
        }

        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, navMeshMaxDistance, NavMesh.AllAreas))
            pos = hit.position;

        if (waveNameText != null) waveNameText.text = "Candy King";
        if (GameManager.Instance != null) GameManager.Instance.bossCanBeDamaged = true;
        currentBoss = Instantiate(candyKingPrefab, pos, candyKingSpawnPoint.rotation);
    }
}
