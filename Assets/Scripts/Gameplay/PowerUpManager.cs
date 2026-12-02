using UnityEngine;
using System.Collections;


namespace PowerDefenceShooter
{
    public class PowerUpManager : MonoBehaviour
    {
        public static PowerUpManager Instance { get; private set; }

        [Header("Player References")]
        public GameObject playerPrefab;

        [Header("Power-Up Effects")]
        public float doubleShotDuration = 20f;
        public float doublePlayerDuration = 10f;
        public float machineGunDuration = 10f;
        public float speedBoostDuration = 8f;

        private PlayerShooter mainShooter;
        private PlayerController mainController;

        private void Awake()
        {
            // Singleton + DontDestroyOnLoad
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Listen for scene loads
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            // Re-find player every time a new scene loads
            FindMainPlayer();
        }

        private void FindMainPlayer()
        {
            mainShooter = null;
            mainController = null;

            PlayerShooter[] shooters = FindObjectsOfType<PlayerShooter>();
            foreach (var shooter in shooters)
            {
                if (shooter.isMainPlayer)
                {
                    mainShooter = shooter;
                    mainController = shooter.GetComponent<PlayerController>();
                    Debug.Log($"[PowerUpManager] Main player found: {mainShooter.name}");
                    return;
                }
            }

            Debug.LogWarning("[PowerUpManager] No main player found with isMainPlayer = true");
        }

        public void ActivatePowerUp(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.DoubleShot:
                    ActivateDoubleShot();
                    break;
                case PowerUpType.DoublePlayer:
                    ActivateDoublePlayer();
                    break;
                case PowerUpType.MachineGun:
                    ActivateMachineGun();
                    break;
                case PowerUpType.SpeedBoost:
                    ActivateSpeedBoost();
                    break;
                case PowerUpType.Nuke:
                    ActivateNuke();
                    break;
            }
        }

        private void ActivateDoubleShot()
        {
            if (mainShooter == null) FindMainPlayer();
            if (mainShooter == null)
            {
                Debug.LogError("[PowerUpManager] Cannot activate DoubleShot — mainShooter is null!");
                return;
            }

            mainShooter.EnableDoubleShot();
            Debug.Log("[PowerUpManager] DoubleShot activated!");
        }

        private void ActivateDoublePlayer()
        {
            if (mainShooter == null || mainController == null) FindMainPlayer();
            if (mainShooter == null || mainController == null || mainShooter.playerClone != null) return;

            Vector3 cloneOffset = new Vector3(2f, 0f, 0f);
            Vector3 clonePos = mainController.transform.position + cloneOffset;

            GameObject clone = Instantiate(playerPrefab, clonePos, mainController.transform.rotation);
            PlayerShooter cloneShooter = clone.GetComponent<PlayerShooter>();
            PlayerController cloneController = clone.GetComponent<PlayerController>();

            if (cloneShooter != null)
            {
                cloneShooter.isMainPlayer = false;
            }

            if (mainController != null && cloneController != null)
            {
                mainController.SetCloneReference(cloneController, cloneOffset);
            }

            mainShooter.playerClone = clone;
            StartCoroutine(EndDoublePlayer(doublePlayerDuration));
        }

        private void ActivateMachineGun()
        {
            if (mainShooter == null) FindMainPlayer();
            if (mainShooter == null) return;

            mainShooter.EnableMachineGun();
            StartCoroutine(EndMachineGun(machineGunDuration));
        }

        private void ActivateSpeedBoost()
        {
            if (mainShooter == null || mainController == null) FindMainPlayer();
            if (mainShooter == null || mainController == null) return;

            mainShooter.EnableSpeedBoost();
            mainController.EnableSpeedBoost();
            StartCoroutine(EndSpeedBoost(speedBoostDuration));
        }

        private void ActivateNuke()
        {
            Enemy[] enemies = FindObjectsOfType<Enemy>();
            EnemySpawner spawner = FindObjectOfType<EnemySpawner>();

            foreach (Enemy enemy in enemies)
            {
                if (enemy != null)
                {
                    enemy.CreateDestroyEffect();
                    if (spawner != null)
                    {
                        spawner.OnEnemyGone(enemy);
                    }
                }
            }
        }

        private IEnumerator EndMachineGun(float duration)
        {
            yield return new WaitForSeconds(duration);
            if (mainShooter != null)
            {
                mainShooter.DisableMachineGun();
            }
        }

        private IEnumerator EndDoublePlayer(float duration)
        {
            yield return new WaitForSeconds(duration);
            if (mainShooter != null && mainShooter.playerClone != null)
            {
                Destroy(mainShooter.playerClone);
                if (mainController != null)
                {
                    mainController.SetCloneReference(null);
                }
                mainShooter.playerClone = null;
            }
        }

        private IEnumerator EndSpeedBoost(float duration)
        {
            yield return new WaitForSeconds(duration);
            if (mainShooter != null && mainController != null)
            {
                mainShooter.DisableSpeedBoost();
                mainController.DisableSpeedBoost();
            }
        }

        public void TriggerCloneShoot()
        {
            if (mainShooter != null && mainShooter.playerClone != null)
            {
                PlayerShooter cloneShooter = mainShooter.playerClone.GetComponent<PlayerShooter>();
                if (cloneShooter != null)
                {
                    cloneShooter.FireBullet();
                }
            }
        }
    }


}