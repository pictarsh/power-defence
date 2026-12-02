using UnityEngine;
namespace PowerDefenceShooter
{
    public class Bullet : MonoBehaviour
    {
        public float m_Speed = 20f;
        public float m_LifeTime = 3f;
        public GameObject m_HitEffectPrefab;

        void Start()
        {
            Destroy(gameObject, m_LifeTime);
        }

        void Update()
        {
            transform.Translate(Vector3.forward * m_Speed * Time.deltaTime);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy"))
            {
                Enemy enemy = other.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(1); // Deal 1 damage
                }
                CreateHitEffect();
                Destroy(gameObject);
            }
            else if (other.CompareTag("PowerUp"))
            {
                PowerUp powerUp = other.GetComponent<PowerUp>();
                if (powerUp != null)
                {
                    powerUp.TakeDamage(1);
                }
                CreateHitEffect();
                Destroy(gameObject);
            }
        }

        public void CreateHitEffect()
        {
            GameObject hit = Instantiate(m_HitEffectPrefab);
            hit.transform.position = transform.position;
            Destroy(hit, 5);
        }
    }
}