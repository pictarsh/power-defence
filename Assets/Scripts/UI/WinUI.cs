using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace PowerDefenceShooter
{
    public class WinUI : MonoBehaviour
    {
        [SerializeField, Space]
        private DataStorage m_DataStorage;

        public void Continue()
        {
            m_DataStorage.LevelNum++;
            if (m_DataStorage.LevelNum > 5)
            {
                m_DataStorage.LevelNum = 1;
            }

            SceneManager.LoadScene("Level-" + m_DataStorage.LevelNum);

        }
    }

}