using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
namespace PowerDefenceShooter
{

    public class LoseUI : MonoBehaviour
    {
        [SerializeField, Space]
        private DataStorage m_DataStorage;
        public void BtnRestart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        public void BtnExit()
        {
            m_DataStorage.LevelNum--;
            SceneManager.LoadScene("MainMenu");
        }

    }

}