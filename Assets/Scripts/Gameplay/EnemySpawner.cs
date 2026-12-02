using UnityEngine;
using System.Collections;

namespace PowerDefenceShooter
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Enemy Settings")]
        public GameObject m_EnemyPrefab;
        public Transform[] m_SpawnPoints;
        public int m_EnemiesPerPoint = 5;
        public float m_SpawnInterval = 1f;

        [Header("Spawn Offset")]
        public Vector3 m_SpawnOffset = Vector3.zero;

        [Header("Per Spawn Point Speeds")]
        [SerializeField] private float[] m_SpawnPointSpeeds;

        [Header("Per Spawn Point Health")]
        [SerializeField] private int[] m_SpawnPointHealth;


        public static System.Action OnWaveCleared;

        private int m_TotalEnemies = 0;
        public int m_ActiveEnemies = 0;
        private int m_SpawnedCount = 0;
        private bool m_AllSpawned = false;

        private Coroutine m_NoEnemyCheckCoroutine;
        public float noEnemyWinTime = 5f;
        void Start()
        {
            if (m_SpawnPoints == null || m_SpawnPoints.Length == 0)
            {
                Debug.LogError("[EnemySpawner] No spawn points assigned!");
                return;
            }

            // Initialize arrays
            if (m_SpawnPointSpeeds == null || m_SpawnPointSpeeds.Length != m_SpawnPoints.Length)
            {
                m_SpawnPointSpeeds = new float[m_SpawnPoints.Length];
                for (int i = 0; i < m_SpawnPoints.Length; i++) m_SpawnPointSpeeds[i] = 3f;
            }

            if (m_SpawnPointHealth == null || m_SpawnPointHealth.Length != m_SpawnPoints.Length)
            {
                m_SpawnPointHealth = new int[m_SpawnPoints.Length];
                for (int i = 0; i < m_SpawnPoints.Length; i++) m_SpawnPointHealth[i] = 1;
            }

            m_TotalEnemies = m_SpawnPoints.Length * m_EnemiesPerPoint;

            foreach (Transform point in m_SpawnPoints)
                StartCoroutine(SpawnEnemies(point));

            m_NoEnemyCheckCoroutine = StartCoroutine(NoEnemyWinCheck());
        }
        private IEnumerator NoEnemyWinCheck()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.5f);


                Enemy[] enemies = FindObjectsOfType<Enemy>();
                if (enemies.Length == 0)
                {

                    float timer = 0f;
                    while (timer < noEnemyWinTime)
                    {
                        yield return null;
                        timer += Time.unscaledDeltaTime;


                        enemies = FindObjectsOfType<Enemy>();
                        if (enemies.Length > 0)
                        {
                            break;
                        }
                    }


                    if (enemies.Length == 0)
                    {
                        Debug.Log("[EnemySpawner] WIN! No enemies for " + noEnemyWinTime + "s!");
                        OnWaveCleared?.Invoke();
                        Time.timeScale = 0f;
                        UISystem.ShowUI("win-ui");
                        yield break;
                    }
                }
            }
        }
        private IEnumerator SpawnEnemies(Transform spawnPoint)
        {
            int index = System.Array.IndexOf(m_SpawnPoints, spawnPoint);
            float speed = m_SpawnPointSpeeds[index];
            int health = m_SpawnPointHealth[index];

            for (int i = 0; i < m_EnemiesPerPoint; i++)
            {
                Vector3 pos = spawnPoint.position + m_SpawnOffset;
                GameObject enemyObj = Instantiate(m_EnemyPrefab, pos, Quaternion.identity);

                Enemy enemy = enemyObj.GetComponent<Enemy>();
                Rigidbody rb = enemyObj.GetComponent<Rigidbody>();

                if (enemy != null)
                {
                    enemy.enabled = false;
                    enemy.SetSpeed(speed);
                    enemy.SetHealth(health);

                    // Subscribe to BOTH destruction events
                    enemy.onDestroyed += () => OnEnemyGone(enemy);
                    enemy.onPassed += () => OnEnemyGone(enemy);
                }

                if (rb != null) rb.isKinematic = true;

                enemyObj.transform.forward = Vector3.back;
                m_ActiveEnemies++;
                m_SpawnedCount++;

                StartCoroutine(EnableEnemy(enemyObj, 0.1f));

                yield return new WaitForSeconds(m_SpawnInterval);
            }

            CheckIfAllSpawned();
        }

        private IEnumerator EnableEnemy(GameObject enemyObj, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (enemyObj != null)
            {
                Enemy enemy = enemyObj.GetComponent<Enemy>();
                Rigidbody rb = enemyObj.GetComponent<Rigidbody>();
                if (enemy != null) enemy.enabled = true;
                if (rb != null) rb.isKinematic = false;
            }
        }

        // Called when ANY enemy is destroyed (killed or passed Z)
        public void OnEnemyGone(Enemy enemy)
        {
            m_ActiveEnemies--;

            // Check win condition
            if (m_AllSpawned && m_ActiveEnemies <= 0)
            {
                StartCoroutine(NoEnemyWinCheck());
            }
        }

        public void CheckIfAllSpawned()
        {
            if (m_SpawnedCount >= m_TotalEnemies)
            {
                m_AllSpawned = true;
                Debug.Log("[EnemySpawner] All enemies spawned.");

                if (m_ActiveEnemies <= 0)
                {
                    OnWaveCleared?.Invoke();
                    Time.timeScale = 0f;
                    UISystem.ShowUI("win-ui");
                }
            }
        }
    }
}