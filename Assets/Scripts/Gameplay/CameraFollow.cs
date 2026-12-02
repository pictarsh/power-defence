using UnityEngine;
namespace PowerDefenceShooter
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Follow Settings")]
        public Transform player;
        public float followSpeed = 5f; // Smoothness
        public float maxLeftOffset = 2f; // Camera shift left limit
        public float maxRightOffset = 2f; // Camera shift right limit

        private Vector3 offset;

        void Start()
        {
            if (player == null)
                player = GameObject.FindGameObjectWithTag("Player").transform;

            offset = transform.position - player.position;
        }

        void LateUpdate()
        {
            if (player == null) return;

            // Get player's X position
            float targetX = player.position.x;

            // Limit camera X offset
            float clampedX = Mathf.Clamp(targetX, -maxLeftOffset, maxRightOffset);

            // Smooth follow (Y/Z fixed, X follows player)
            Vector3 targetPosition = new Vector3(clampedX, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
        }
    }
}