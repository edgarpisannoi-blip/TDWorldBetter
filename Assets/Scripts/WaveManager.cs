using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

[System.Serializable]
public class WaveData
{
    public float duration = 10f;
    public int easyEnemies = 5;
    public int hardEnemies = 2;
    public int middleEnemies = 1;
}

public class WaveManager : MonoBehaviour
{
    public WaveData[] waves;
    public Button startWaveButton;

    public GameObject easyEnemyPrefab;
    public GameObject hardEnemyPrefab;
    public GameObject middleEnemyPrefab;

    public Transform[] wayPoints;

    public TextMeshProUGUI waveTxt;

    private int currentWaveIndex = 0;
    private bool waveRunning = false;

    void Start()
    {
        startWaveButton.onClick.AddListener(StartWave);
    }

    private void StartWave()
    {
       if (waveRunning) return;
       if (currentWaveIndex >= waves.Length) return;

        StartCoroutine(RunWave());
    }

    IEnumerator RunWave()
    {
        waveRunning = true;
        startWaveButton.interactable = false;

        WaveData wave = waves[currentWaveIndex];

        for (int i = 0; i < wave.easyEnemies; i++)
        {
            SpawnEnemy(easyEnemyPrefab);
            yield return new WaitForSeconds((wave.duration /3) / wave.easyEnemies);
        }

        for (int i = 0; i < wave.hardEnemies; i++)
        {
            SpawnEnemy(hardEnemyPrefab);
            yield return new WaitForSeconds((wave.duration /3) / wave.hardEnemies);
        }

        for (int i = 0; i < wave.middleEnemies; i++)
        {
            SpawnEnemy(middleEnemyPrefab);
            yield return new WaitForSeconds((wave.duration / 3) / wave.middleEnemies);
        }

        yield return new WaitForSeconds(wave.duration / 3);

        waveRunning = false;
        startWaveButton.interactable = true;
        currentWaveIndex++;
        waveTxt.text = (currentWaveIndex + 1).ToString();
    }

    void SpawnEnemy(GameObject prefab)
    {
        GameObject e = Instantiate(prefab, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        enemy.waypoints = wayPoints;
    }
}
