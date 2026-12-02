using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PowerDefenceShooter
{
    public class StartUI : MonoBehaviour
    {
        [SerializeField, Space]
        private DataStorage m_DataStorage;


        public void StartGame()
        {

            m_DataStorage.LevelNum++;
            if (m_DataStorage.LevelNum <= 5)
            {
                SceneManager.LoadScene("Level-" + m_DataStorage.LevelNum);
            }
            else
            {
                SceneManager.LoadScene("Level-1");
            }


        }
    }

}