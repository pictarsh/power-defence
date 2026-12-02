using UnityEngine;
using UnityEngine.EventSystems;
namespace PowerDefenceShooter
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float m_MoveSpeed = 8f;
        public float m_LeftLimit = -2.5f;
        public float m_RightLimit = 2.5f;

        [Header("References")]
        public Rigidbody m_Rigidbody;


        private Vector3 m_TargetPosition;
        private bool m_IsDragging = false;
        private Vector3 m_DragOffsetWorld;
        private PlayerController m_CloneController;
        private Vector3 m_CloneOffset = Vector3.zero;


        [Header("Speed Boost")]
        private bool m_IsSpeedBoost = false;
        private float m_NormalMoveSpeed;
        public float m_SpeedBoostMoveSpeed = 12f;


        void Reset()
        {
            m_Rigidbody = GetComponent<Rigidbody>();
        }

        void Start()
        {


            m_TargetPosition = transform.position;
            m_NormalMoveSpeed = m_MoveSpeed;
        }


        void Update()
        {

            if (GetComponent<PlayerShooter>().isMainPlayer)
            {
                HandleInput();
                SyncCloneWithOffset();
            }
        }


        void FixedUpdate()
        {
            float delta = m_TargetPosition.x - m_Rigidbody.position.x;
            Animator anim = GetComponentInChildren<Animator>();
            CharacterBody body = GetComponentInChildren<CharacterBody>();

            // Movement speed setup
            float currentSpeed = m_IsSpeedBoost ? m_SpeedBoostMoveSpeed : m_NormalMoveSpeed;

            // Calculate new position
            Vector3 newPos = Vector3.MoveTowards(
                                m_Rigidbody.position,
                                m_TargetPosition,
                                currentSpeed * Time.fixedDeltaTime);

            // Clamp within limits
            newPos.x = Mathf.Clamp(newPos.x, m_LeftLimit, m_RightLimit);

            // Detect if player is actually moving
            float moveDelta = Mathf.Abs(m_Rigidbody.position.x - newPos.x);
            bool isMoving = moveDelta > 0.001f;

            // Update animation only if truly moving
            anim.SetFloat("RunBlend", isMoving ? 1f : 0f);

            // Adjust facing direction
            if (isMoving)
                body.transform.forward = (delta > 0) ? Vector3.right : Vector3.left;
            else
                body.transform.forward = Vector3.forward;

            // Apply movement
            m_Rigidbody.MovePosition(newPos);
        }



        private void LateUpdate()
        {
            CharacterBody body = GetComponentInChildren<CharacterBody>();
            body.m_UpperAimBase.forward = body.m_UpperAimBase.localRotation * Vector3.forward;
        }


        void HandleInput()
        {
            float currentSpeed = m_IsSpeedBoost ? m_SpeedBoostMoveSpeed : m_NormalMoveSpeed;

            if (!InputControl.Instance.m_MobileControl)
            {
                float hor = Input.GetAxis("Horizontal");
                if (Mathf.Abs(hor) > 0.001f)
                    m_TargetPosition += Vector3.right * hor * currentSpeed * Time.deltaTime;
                return;
            }


            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);


                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return;


                float bottom40Percent = Screen.height * 0.4f;
                if (touch.position.y > bottom40Percent)
                    return;

                float half = Screen.width * 0.5f;
                if (touch.position.x < half)
                    m_TargetPosition += Vector3.left * currentSpeed * Time.deltaTime;
                else
                    m_TargetPosition += Vector3.right * currentSpeed * Time.deltaTime;
            }

            m_TargetPosition.x = Mathf.Clamp(m_TargetPosition.x, m_LeftLimit, m_RightLimit);
            m_TargetPosition.y = transform.position.y;
            m_TargetPosition.z = transform.position.z;
        }

        private Vector3 ScreenToWorldX(Vector3 screenPos)
        {
            Camera cam = Camera.main;
            if (cam == null) return transform.position;

            Ray ray = cam.ScreenPointToRay(screenPos);
            float planeY = transform.position.y;

            if (Mathf.Approximately(ray.direction.y, 0f)) return transform.position;

            float t = (planeY - ray.origin.y) / ray.direction.y;
            return ray.origin + ray.direction * t;
        }



        public void SetCloneReference(PlayerController clone, Vector3 offset = default)
        {
            m_CloneController = clone;
            if (clone != null && offset != default)
            {
                m_CloneOffset = offset;

            }
            else
            {
                m_CloneController = null;
                m_CloneOffset = Vector3.zero;

            }
        }

        private void SyncCloneWithOffset()
        {
            if (m_CloneController != null && m_CloneOffset != Vector3.zero)
            {
                Vector3 cloneTarget = m_TargetPosition + m_CloneOffset;
                m_CloneController.SetTargetPosition(cloneTarget);
            }
        }

        public void SetTargetPosition(Vector3 target) => m_TargetPosition = target;



        public void EnableSpeedBoost()
        {
            m_IsSpeedBoost = true;

        }

        public void DisableSpeedBoost()
        {
            m_IsSpeedBoost = false;
            m_MoveSpeed = m_NormalMoveSpeed;

        }
    }
}