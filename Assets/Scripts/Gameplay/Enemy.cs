using UnityEngine;
using TMPro;
namespace PowerDefenceShooter
{
    public class Enemy : MonoBehaviour
    {
        [Header("Menu Mode")]
        public bool isMainMenuEnemy = false;
        public float m_Speed = 3f;
        public Vector3 m_MoveDirection = Vector3.back;
        public float m_DestroyZ = -10f;
        public TextMeshPro m_LifeText;

        private int m_Life = 1;
        public GameObject m_DestroyEffectPrefab;

        // Events
        public System.Action onDestroyed;
        public System.Action onPassed;

        private PlayerHealth m_PlayerHealth;

        private void Start()
        {
            UpdateLifeText();
        }

        private void Update()
        {
            if (isMainMenuEnemy)
            {
                transform.Translate(m_MoveDirection * m_Speed * Time.deltaTime);
                return;
            }

            transform.Translate(m_MoveDirection * m_Speed * Time.deltaTime);

            // Enemy passes Z → destroyed
            if (transform.position.z < m_DestroyZ)
            {
                if (m_PlayerHealth == null)
                    m_PlayerHealth = FindObjectOfType<PlayerHealth>();

                if (m_PlayerHealth != null)
                    m_PlayerHealth.TakeDamage(1);

                onPassed?.Invoke();
                CreateDestroyEffect();
                return;
            }
        }

        public void TakeDamage(int damage)
        {
            m_Life -= damage;
            UpdateLifeText();

            if (m_Life <= 0)
            {
                onDestroyed?.Invoke();
                CreateDestroyEffect();
            }
        }

        private void UpdateLifeText()
        {
            if (m_LifeText != null)
                m_LifeText.text = m_Life.ToString();
        }

        public void CreateDestroyEffect()
        {
            GameObject effect = Instantiate(m_DestroyEffectPrefab);
            effect.transform.position = transform.position + new Vector3(0, 1, 0);
            Destroy(effect, 5);
            Destroy(gameObject);
        }

        public void SetSpeed(float speed) => m_Speed = speed;
        public void SetHealth(int health)
        {
            m_Life = health;
            UpdateLifeText();
        }
    }
}