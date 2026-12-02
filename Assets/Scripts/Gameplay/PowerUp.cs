using UnityEngine;
using TMPro;

namespace PowerDefenceShooter
{
    public enum PowerUpType
    {
        DoubleShot,
        DoublePlayer,
        MachineGun,
        SpeedBoost,
        Nuke
    }

    public class PowerUp : MonoBehaviour
    {
        [HideInInspector] public float m_Speed = 2f;
        [HideInInspector] public int m_Life = 10;
        [HideInInspector] public Vector3 m_MoveDirection = Vector3.back;
        [HideInInspector] public float m_DestroyZ = -10f;
        public TextMeshPro m_LifeText;
        public PowerUpType m_Type = PowerUpType.DoubleShot;

        public GameObject m_DestroyEffectPrefab;

        private void Start()
        {
            UpdateLifeText();
        }

        private void Update()
        {
            transform.Translate(m_MoveDirection * m_Speed * Time.deltaTime);
            if (transform.position.z < m_DestroyZ) Destroy(gameObject);
        }

        public void TakeDamage(int damage)
        {
            m_Life -= damage;
            UpdateLifeText();
            if (m_Life <= 0)
            {
                AddPowerUpToPlayer();
                CreateDestroyEffect();
                Destroy(gameObject);
            }
        }

        private void UpdateLifeText()
        {
            if (m_LifeText != null) m_LifeText.text = m_Life.ToString();
        }

        private void AddPowerUpToPlayer()
        {
            if (PowerUpManager.Instance != null)
            {
                PowerUpManager.Instance.ActivatePowerUp(m_Type);
            }
        }

        public void CreateDestroyEffect()
        {
            GameObject hit = Instantiate(m_DestroyEffectPrefab);
            hit.transform.position = transform.position + new Vector3(0, 1, 0);
            Destroy(hit, 5);
        }


        public void SetPowerUpSettings(PowerUpSpawner.PowerUpSettings settings, Vector3 moveDirection, float destroyZ)
        {
            m_Speed = settings.speed;
            m_Life = settings.life;
            m_MoveDirection = moveDirection;
            m_DestroyZ = destroyZ;
            UpdateLifeText();
        }
    }
}