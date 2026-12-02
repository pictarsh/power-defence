using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace PowerDefenceShooter
{
    public class InGameUI : MonoBehaviour
    {
        [SerializeField, Space] private DataStorage m_DataStorage;
        [SerializeField] private Text Text_LevelNum;
        [SerializeField] public Text Text_DoubleShotCount;

        [Header("Shoot Button")]
        [SerializeField] public Button Btn_Shoot;

        // STATIC FLAG - No singleton needed
        public static bool ShootButtonPressed = false;

        public static InGameUI Current;

        private void Awake()
        {
            // Robust singleton
            if (Current != null && Current != this)
            {
                Destroy(gameObject);
                return;
            }
            Current = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Text_DoubleShotCount.gameObject.SetActive(false);

            // Show button only on mobile
            bool mobile = InputControl.Instance != null && InputControl.Instance.m_MobileControl;
            if (Btn_Shoot != null)
            {
                Btn_Shoot.gameObject.SetActive(mobile);

                // Wire button in code
                Btn_Shoot.onClick.RemoveAllListeners();
                Btn_Shoot.onClick.AddListener(() =>
                {
                    ShootButtonPressed = true;
                });
            }

        }

        private void Update()
        {
            Text_LevelNum.text = "Level " + m_DataStorage.LevelNum;
        }


        // PUBLIC API
        public void BtnRestart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        public void BtnExit()
        {

            m_DataStorage.LevelNum--;
            SceneManager.LoadScene("MainMenu");
        }


        public static bool WasShootPressed()
        {
            bool pressed = ShootButtonPressed;
            ShootButtonPressed = false;
            return pressed;
        }
    }
}