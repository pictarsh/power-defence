using UnityEngine;
namespace PowerDefenceShooter
{
    public class CameraOrbit : MonoBehaviour
    {
        [Header("Orbit Settings")]
        public Transform target; // Player center
        public float orbitRadius = 10f;
        public float orbitHeight = 5f;
        public float orbitSpeed = 1f;

        void Start()
        {
            if (target == null)
                target = GameObject.FindWithTag("Player").transform;
        }

        void Update()
        {
            if (target == null) return;

            float angle = Time.time * orbitSpeed;
            Vector3 offset = new Vector3(
                Mathf.Sin(angle) * orbitRadius,
                orbitHeight,
                Mathf.Cos(angle) * orbitRadius
            );
            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }
}