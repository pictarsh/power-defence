using UnityEngine;
using System.Collections;
using TMPro;

namespace PowerDefenceShooter
{
    public class PlayerShooter : MonoBehaviour
    {
        [Header("Shooting")]
        public GameObject m_BulletPrefab;
        public Transform m_FirePoint;
        public float m_FireRate = 0.2f;
        private float m_NextFireTime = 0f;
        public GameObject m_FireEffectPrefab;

        [Header("Double Shot")]
        private bool m_IsDoubleShot = false;
        public float m_DoubleShotInterval = 0.05f;
        public int m_MaxDoubleShots = 5;
        private int m_RemainingDoubleShots = 0;

        [Header("Machine Gun")]
        private bool m_IsMachineGun = false;
        private float m_NormalFireRate;
        public float m_MachineGunFireRate = 0.08f;

        [Header("Speed Boost")]
        private bool m_IsSpeedBoost = false;
        public float m_SpeedBoostFireRate = 0.12f;

        [HideInInspector] public GameObject playerClone;
        [HideInInspector] public bool isMainPlayer = true;



        void Start()
        {
            m_NormalFireRate = m_FireRate;
            m_NextFireTime = 0f; // ← CRITICAL: Reset timer
        }

        void Update()
        {
            // Force main player
            if (this == FindObjectOfType<PlayerShooter>())
                isMainPlayer = true;

            if (!isMainPlayer) return;



            bool fireNow = false;

            if (InputControl.Instance.m_MobileControl)
            {
                if (InGameUI.WasShootPressed())
                {
                    fireNow = true;
                }
            }
            else
            {
                if (Input.GetKey(KeyCode.Space))
                    fireNow = true;
            }

            if (fireNow && (m_NextFireTime <= 0f || Time.time >= m_NextFireTime))
            {
                Shoot();

                float rate = m_IsSpeedBoost ? m_SpeedBoostFireRate :
                             m_IsMachineGun ? m_MachineGunFireRate : m_FireRate;

                m_NextFireTime = Time.time + rate;
            }
        }

        void Shoot()
        {
            if (m_IsDoubleShot)
            {
                FireBullet();
                NotifyPowerUpManagerShoot();
                StartCoroutine(FireSecondBullet());

                m_RemainingDoubleShots--;
                InGameUI.Current.Text_DoubleShotCount.gameObject.SetActive(true);
                InGameUI.Current.Text_DoubleShotCount.text = $"Double Shot: {m_RemainingDoubleShots}";

                if (m_RemainingDoubleShots <= 0)
                {
                    EndDoubleShot();
                }
            }
            else
            {
                FireBullet();
                NotifyPowerUpManagerShoot();
            }
        }

        public void FireBullet()
        {
            if (m_BulletPrefab != null && m_FirePoint != null)
            {
                Instantiate(m_BulletPrefab, m_FirePoint.position, m_FirePoint.rotation);
                if (m_FireEffectPrefab != null)
                {
                    GameObject effect = Instantiate(m_FireEffectPrefab, m_FirePoint.position, Quaternion.identity);
                    effect.transform.SetParent(transform, true);
                    Destroy(effect, 5f);
                }
            }
        }

        private IEnumerator FireSecondBullet()
        {
            yield return new WaitForSeconds(m_DoubleShotInterval);
            FireBullet();
            NotifyPowerUpManagerShoot();
        }

        public void EnableDoubleShot()
        {
            m_IsDoubleShot = true;
            m_RemainingDoubleShots = m_MaxDoubleShots;
            if (InGameUI.Current.Text_DoubleShotCount != null)
                InGameUI.Current.Text_DoubleShotCount.text = $"Double Shot: {m_MaxDoubleShots}";
        }

        private void EndDoubleShot()
        {
            m_IsDoubleShot = false;
            if (InGameUI.Current.Text_DoubleShotCount != null)
                InGameUI.Current.Text_DoubleShotCount.gameObject.SetActive(false);
        }

        public void NotifyPowerUpManagerShoot()
        {
            if (PowerUpManager.Instance != null)
                PowerUpManager.Instance.TriggerCloneShoot();
        }

        public void EnableMachineGun()
        {
            m_IsMachineGun = true;
        }

        public void DisableMachineGun()
        {
            m_IsMachineGun = false;
            m_FireRate = m_NormalFireRate;
        }

        public void EnableSpeedBoost()
        {
            m_IsSpeedBoost = true;
        }

        public void DisableSpeedBoost()
        {
            m_IsSpeedBoost = false;
        }
    }
}