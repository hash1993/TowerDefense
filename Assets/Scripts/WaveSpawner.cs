using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class WaveSpawner : MonoBehaviour
{
    public static int EnemiesAlive = 0;

    public Wave[] waves;

    public Transform[] spawnPoints;
    public Transform playerTower;

    public float timeBetweenWaves = 5f;

    private float countdown = 3f;
    public Text waveCountdownText;
    public Text WaveNumber;

    public GameManager gameManager;

    private int waveIndex = 0;
    private bool isSpawningWave = false;

    public GameObject GamePreparePanel;
    public Text GamePrepareTimerText;

    void Start()
    {
        EnemiesAlive = 0; // Reset EnemiesAlive at the start
        StartCoroutine(HandleWaves());
        WaveNumber.text = (PlayerStats.Rounds.ToString())+"/10";
    }

    /*IEnumerator HandleWaves()
    {
        while (waveIndex < waves.Length)
        {
            if (EnemiesAlive > 0 || isSpawningWave)
            {
                yield return null;
                continue;
            }
            if (!GameManager.GameIsOver)
            {
                // 🔹 Preparation Phase
                yield return StartCoroutine(PreparationPhase());
                waveCountdownText.text = string.Format("{0:00.00}", countdown);

                while (countdown > 0)
                {
                    countdown -= Time.deltaTime;
                    waveCountdownText.text = string.Format("{0:00.00}", Mathf.Clamp(countdown, 0f, Mathf.Infinity));
                    yield return null;
                }
                countdown = timeBetweenWaves;
                StartCoroutine(SpawnWave());
                isSpawningWave = true;
                yield return new WaitForSeconds(timeBetweenWaves);
            }
            else
            {
                yield break;
            }


            *//* if (!GameManager.GameIsOver)
             {
                 StartCoroutine(SpawnWave());
                 isSpawningWave = true;
                 yield return new WaitForSeconds(timeBetweenWaves);
             }*//*

        }

        // Ensure that the win condition is only checked once all waves are complete and no enemies are alive
        while (EnemiesAlive > 0)
        {
            yield return null;
        }

        gameManager.WinLevel();
    }*/
    /*IEnumerator HandleWaves()
    {
        while (waveIndex < waves.Length)
        {
            if (EnemiesAlive > 0 || isSpawningWave)
            {
                yield return null;
                continue;
            }

            if (!GameManager.GameIsOver)
            {
                // 🔹 Preparation Phase
                yield return StartCoroutine(PreparationPhase());

                waveCountdownText.text = string.Format("{0:00.00}", countdown);

                while (countdown > 0)
                {
                    countdown -= Time.deltaTime;
                    waveCountdownText.text = string.Format("{0:00.00}", Mathf.Clamp(countdown, 0f, Mathf.Infinity));
                    yield return null;
                }

                countdown = timeBetweenWaves;

                StartCoroutine(SpawnWave());
                isSpawningWave = true;

                // ❌ Pehle yahan wait hota tha sirf timeBetweenWaves ka
                yield return new WaitForSeconds(timeBetweenWaves);

                // ✅ Ab yahan wait kare jab tak enemies alive ho
                while (EnemiesAlive > 0)
                {
                    yield return null;
                }

                // ✅ Wave end ho gayi -> ab card spawn karo
                GameManager.Instance.SpawnRandomCard();
            }
            else
            {
                yield break;
            }
        }

        // ✅ Win condition: all waves done + no enemies left
        while (EnemiesAlive > 0)
        {
            yield return null;
        }

        gameManager.WinLevel();
    }*/
    IEnumerator HandleWaves()
    {
        while (waveIndex < waves.Length)
        {
            if (EnemiesAlive > 0 || isSpawningWave)
            {
                yield return null;
                continue;
            }

            if (!GameManager.GameIsOver)
            {
                // ✅ Wave complete hone ke baad pehle card spawn karo
                // WaveSpawner.cs -> HandleWaves ke andar
                // ✅ Wave end ho gayi -> ab card spawn karo
                if (PlayerStats.Rounds > 0) // 👈 first wave skip
                {
                    yield return StartCoroutine(ShowCardPhase());
                }


                // ✅ Card khatam hone ke baad ab preparation phase chalayega
                yield return StartCoroutine(PreparationPhase());

                waveCountdownText.text = string.Format("{0:00.00}", countdown);

                while (countdown > 0)
                {
                    countdown -= Time.deltaTime;
                    waveCountdownText.text = string.Format("{0:00.00}", Mathf.Clamp(countdown, 0f, Mathf.Infinity));
                    yield return null;
                }

                countdown = timeBetweenWaves;

                StartCoroutine(SpawnWave());
                isSpawningWave = true;

                yield return new WaitForSeconds(timeBetweenWaves);

                while (EnemiesAlive > 0)
                {
                    yield return null;
                }
            }
            else
            {
                yield break;
            }
        }

        while (EnemiesAlive > 0)
        {
            yield return null;
        }

        gameManager.WinLevel();
    }

    IEnumerator ShowCardPhase()
    {
        GameObject card = GameManager.Instance.SpawnRandomCard(); // ab SpawnRandomCard return karega card instance

        if (card != null)
        {
            // Wait jab tak card active hai
            while (card != null)
            {
                yield return null;
            }
        }
    }


    IEnumerator PreparationPhase()
    {
        GamePreparePanel.gameObject.SetActive(true);

        // Use the same countdown variable
        countdown = 3f;  // 👈 Preparation ka time reset karo (3 sec)

        while (countdown > 0)
        {
            GamePrepareTimerText.text = Mathf.Ceil(countdown).ToString();
            countdown -= Time.deltaTime;
            yield return null;
        }

        GamePreparePanel.gameObject.SetActive(false);
    }
    /*IEnumerator SpawnWave()
    {
        PlayerStats.Rounds++;

        Wave wave = waves[waveIndex];

        EnemiesAlive = wave.count;

        for (int i = 0; i < wave.count; i++)
        {
            SpawnEnemy(wave.enemy[i]);
            yield return new WaitForSeconds(1f / wave.rate);
        }

        waveIndex++;
        isSpawningWave = false;
    }*/
    IEnumerator SpawnWave()
    {
        PlayerStats.Rounds++;
        WaveNumber.text = (PlayerStats.Rounds.ToString()) + "/10";
        Wave wave = waves[waveIndex];

        // Total enemies alive = sum of all enemy group counts
        EnemiesAlive = 0;
        foreach (var group in wave.enemyGroups)
        {
            EnemiesAlive += group.count;
        }

        // Loop through all enemy groups
        foreach (var group in wave.enemyGroups)
        {
            for (int i = 0; i < group.count; i++)
            {
                // Random spawn point (or fix one if you want)
                int pathIndex = Random.Range(0, Waypoints.paths.Length);
                SpawnEnemy(group.enemyPrefab, pathIndex);

                //SpawnEnemy(group.enemyPrefab,spawnPoint);
                yield return new WaitForSeconds(1f / wave.rate);
            }
        }

        waveIndex++;
        isSpawningWave = false;

    }


    /*void SpawnEnemy(GameObject enemy)
    {
        GameObject spawnedEnemy = Instantiate(enemy, spawnPoint.position, spawnPoint.rotation);
        EnemyAttack enemyAttack = spawnedEnemy.GetComponent<EnemyAttack>();
        if (enemyAttack != null)
        {
            enemyAttack.target = playerTower;
        }
    }*/
    void SpawnEnemy(GameObject enemyPrefab, int pathIndex)
    {
        // spawn at the spawn point (Path root)
        Transform spawnPoint = Waypoints.spawnPoints[pathIndex];
        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);

        // give this enemy the correct path
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.SetPath(pathIndex);
        }
    }


}
