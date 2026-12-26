﻿using System.Collections;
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
    private GameObject currentBoss;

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

    void Start()
    {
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

    private IEnumerator SpawnEnemyType(EnemyType type)
    {
        if (type.prefab == null) yield break;
        if (spawnPoints == null || spawnPoints.Length == 0) yield break;

        while (waveRunning)
        {
            Vector3 pos = spawnPoints[Random.Range(0, spawnPoints.Length)].position;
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

            // Enemy movement target ver (varsa)
            EnemyMovement em = enemy.GetComponent<EnemyMovement>();
            if (em != null)
            {
                if (playerTransform != null) em.SetTarget(playerTransform);
            }

            yield return new WaitForSeconds(type.spawnInterval);
        }
    }

    private IEnumerator BossSequence()
    {
        // Boss dialogue
        if (bossDialoguePanel != null && bossDialogueText != null)
        {
            bossDialoguePanel.SetActive(true);
            bossDialogueText.text = "Candy King: Now you made me mad!";
            yield return new WaitForSeconds(bossDialogueDuration);
            bossDialoguePanel.SetActive(false);
        }

        // Spawn boss
        if (candyKingPrefab != null && candyKingSpawnPoint != null)
        {
            currentBoss = Instantiate(candyKingPrefab, candyKingSpawnPoint.position, candyKingSpawnPoint.rotation);
        }

        // Boss minion phase
        yield return StartCoroutine(RunBossMinionPhase());

        // Buradan sonra: boss damage açma / boss fight logic vs.
        Debug.Log("Boss is now vulnerable (hook your logic here).");
        if (GameManager.Instance != null)
        GameManager.Instance.bossCanBeDamaged = true;

    }

    private IEnumerator RunBossMinionPhase()
    {
        waveRunning = true;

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
        UpdateWaveUI("Boss Minions", 0f);

        waveRunning = false;
        Debug.Log("Boss minion phase over. Player can focus on Candy King now.");
    }
}
