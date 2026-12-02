using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace PowerDefenceShooter
{

    [CreateAssetMenu(fileName = "DataStorage", menuName = "CustomObjects/DataStorage", order = 1)]
    public class DataStorage : ScriptableObject
    {

        public int LevelNum;



        public void SaveData()
        {
            PlayerPrefs.SetInt("LevelNum", LevelNum);
            PlayerPrefs.Save();
        }

        public void LoadData()
        {
            LevelNum = PlayerPrefs.GetInt("LevelNum", 0);

        }

        public void ResetSaveData()
        {
            SaveData();
        }

        public bool CheckInternet()
        {
            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork || Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
                return true;



            return false;
        }

    }

}