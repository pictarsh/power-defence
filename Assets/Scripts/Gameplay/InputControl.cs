using UnityEngine;

namespace PowerDefenceShooter
{
    public class InputControl : MonoBehaviour
    {

        public bool m_MobileControl = false;

        public static InputControl Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}