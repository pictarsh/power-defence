using UnityEngine;
namespace PowerDefenceShooter
{
    public class PowerUpSpawner : MonoBehaviour
    {
        [Header("Power-Up Prefabs")]
        public GameObject m_DoubleShotPrefab;
        public GameObject m_DoublePlayerPrefab;
        public GameObject m_MachineGunPrefab;
        public GameObject m_SpeedBoostPrefab;
        public GameObject m_NukePrefab;

        [Header("Spawn Points")]
        public Transform[] m_SpawnPoints;

        [Header("Spawning")]
        public int m_TotalPowerUpsToSpawn = 10;
        public float m_SpawnInterval = 5f;

        [Header("Power-Up Weights (Total = 100%)")]
        public int m_DoubleShotWeight = 20;
        public int m_DoublePlayerWeight = 20;
        public int m_MachineGunWeight = 20;
        public int m_SpeedBoostWeight = 20;
        public int m_NukeWeight = 20;


        [Header("Double Shot Settings")]
        public float m_DoubleShotSpeed = 2f;
        public int m_DoubleShotLife = 10;

        [Header("Double Player Settings")]
        public float m_DoublePlayerSpeed = 2f;
        public int m_DoublePlayerLife = 10;

        [Header("Machine Gun Settings")]
        public float m_MachineGunSpeed = 2f;
        public int m_MachineGunLife = 10;

        [Header("Speed Boost Settings")]
        public float m_SpeedBoostSpeed = 2f;
        public int m_SpeedBoostLife = 10;

        [Header("Nuke Settings")]
        public float m_NukeSpeed = 2f;
        public int m_NukeLife = 10;

        [Header("Global Settings")]
        public Vector3 m_MoveDirection = Vector3.back;
        public float m_DestroyZ = -10f;

        private int m_SpawnedCount = 0;
        private bool m_SpawningStopped = false;

        void Start()
        {
            InvokeRepeating(nameof(SpawnPowerUp), 2f, m_SpawnInterval);
        }

        private void SpawnPowerUp()
        {
            if (m_SpawnedCount >= m_TotalPowerUpsToSpawn || m_SpawningStopped)
            {
                CancelInvoke(nameof(SpawnPowerUp));
                return;
            }

            int index = Random.Range(0, m_SpawnPoints.Length);
            Transform spawnPoint = m_SpawnPoints[index];

            int totalWeight = m_DoubleShotWeight + m_DoublePlayerWeight + m_MachineGunWeight +
                              m_SpeedBoostWeight + m_NukeWeight;

            int randomWeight = Random.Range(0, totalWeight);
            GameObject powerUpPrefab;
            PowerUpSettings settings;

            if (randomWeight < m_DoubleShotWeight)
            {
                powerUpPrefab = m_DoubleShotPrefab;
                settings = new PowerUpSettings(m_DoubleShotSpeed, m_DoubleShotLife);
            }
            else if (randomWeight < m_DoubleShotWeight + m_DoublePlayerWeight)
            {
                powerUpPrefab = m_DoublePlayerPrefab;
                settings = new PowerUpSettings(m_DoublePlayerSpeed, m_DoublePlayerLife);
            }
            else if (randomWeight < m_DoubleShotWeight + m_DoublePlayerWeight + m_MachineGunWeight)
            {
                powerUpPrefab = m_MachineGunPrefab;
                settings = new PowerUpSettings(m_MachineGunSpeed, m_MachineGunLife);
            }
            else if (randomWeight < m_DoubleShotWeight + m_DoublePlayerWeight + m_MachineGunWeight + m_SpeedBoostWeight)
            {
                powerUpPrefab = m_SpeedBoostPrefab;
                settings = new PowerUpSettings(m_SpeedBoostSpeed, m_SpeedBoostLife);
            }
            else
            {
                powerUpPrefab = m_NukePrefab;
                settings = new PowerUpSettings(m_NukeSpeed, m_NukeLife);
            }

            GameObject obj = Instantiate(powerUpPrefab, spawnPoint.position, Quaternion.identity);
            obj.transform.forward = Vector3.back;


            PowerUp powerUp = obj.GetComponent<PowerUp>();
            if (powerUp != null)
            {
                powerUp.SetPowerUpSettings(settings, m_MoveDirection, m_DestroyZ);
            }

            m_SpawnedCount++;

        }

        public void StopSpawning()
        {
            m_SpawningStopped = true;
        }


        [System.Serializable]
        public class PowerUpSettings
        {
            public float speed;
            public int life;

            public PowerUpSettings(float speed, int life)
            {
                this.speed = speed;
                this.life = life;
            }
        }
    }
}