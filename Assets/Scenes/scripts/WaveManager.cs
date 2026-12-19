using System.Collections;
using TMPro;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private TMP_Text waveText;

    [SerializeField] private int totalWaves = 5;
    [SerializeField] private int firstWaveEnemies = 3;
    [SerializeField] private int extraPerWave = 2;
    [SerializeField] private float firstDelay = 5f;
    [SerializeField] private float restTime = 10f;
    [SerializeField] private float spawnInterval = 0.8f;
    [SerializeField] private float speedBonusPerWave = 0.3f;

    public void StartWaves()
    {
        StartCoroutine(WaveRoutine());
    }

    private IEnumerator WaveRoutine()
    {
        GameController game = GameController.Instance;

        for (int wave = 1; wave <= totalWaves; wave++)
        {
            game.SetState(GameState.Preparing);

            // cuenta regresiva antes de cada oleada
            float wait = (wave == 1) ? firstDelay : restTime;
            while (wait > 0f)
            {
                if (!game.IsPlaying()) yield break;

                waveText.text = "Oleada " + wave + " en " + Mathf.CeilToInt(wait) + " s";
                wait -= Time.deltaTime;
                yield return null;
            }

            game.SetState(GameState.WaveActive);
            waveText.text = "Oleada " + wave + " de " + totalWaves;

            // aparecen los enemigos de a uno
            int count = firstWaveEnemies + extraPerWave * (wave - 1);
            for (int i = 0; i < count; i++)
            {
                if (!game.IsPlaying()) yield break;

                SpawnEnemy(wave);
                yield return new WaitForSeconds(spawnInterval);
            }

            // se espera a que mueran todos
            while (Enemy.AliveCount > 0)
            {
                if (!game.IsPlaying()) yield break;
                yield return null;
            }
        }

        game.Victory();
    }

    private void SpawnEnemy(int wave)
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // oleada 1: solo el primer tipo, oleada 2: los dos primeros, etc.
        int types = Mathf.Min(wave, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[Random.Range(0, types)];

        GameObject enemy = Instantiate(prefab, point.position, point.rotation);
        enemy.GetComponent<Enemy>().AddSpeed(speedBonusPerWave * (wave - 1));
    }
}