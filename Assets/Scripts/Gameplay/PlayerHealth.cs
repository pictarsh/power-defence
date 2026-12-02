using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PowerDefenceShooter
{
    public class PlayerHealth : MonoBehaviour
    {
        public GameObject m_HitEffectPrefab;
        [Header("Health Settings")]
        public int maxHealth = 5;
        public float damageDelay = 1f;
        private int currentHealth;
        private float lastDamageTime;

        [Header("UI References")]
        public Slider healthBar;
        public TextMeshProUGUI healthText; // "5/5"


        void Start()
        {
            currentHealth = maxHealth;
            UpdateUI();
        }

        void OnTriggerEnter(Collider other)
        {
            if (Time.time < lastDamageTime + damageDelay) return;

            if (other.CompareTag("Enemy"))
            {
                TakeDamage(1);
                CreateHitEffect();
                Destroy(other.gameObject);

                return;
            }
        }

        public void TakeDamage(int damage)
        {
            lastDamageTime = Time.time;
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth); // No negative health

            UpdateUI();

            if (currentHealth <= 0)
            {
                GameOver();
            }
        }
        private void UpdateUI()
        {
            if (healthBar != null)
            {
                healthBar.maxValue = maxHealth;
                healthBar.value = currentHealth;

                Image fillImage = healthBar.fillRect.GetComponent<Image>();
                if (fillImage != null)
                {
                    if (currentHealth <= maxHealth / 2)
                    {
                        fillImage.color = Color.red; // Red when low
                    }
                    else
                    {
                        fillImage.color = Color.green; // Green when full
                    }
                }
            }

            if (healthText != null)
            {
                healthText.text = $"{currentHealth}/{maxHealth}";
            }
        }

        private void GameOver()
        {

            Time.timeScale = 0f; // Pause game
            UISystem.ShowUI("lose-ui");

        }
        public void CreateHitEffect()
        {
            GameObject hit = Instantiate(m_HitEffectPrefab);
            hit.transform.position = transform.position;
            Destroy(hit, 5);
        }
    }
}