
using System.IO;
using Player.Save.Data;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEngine;

namespace Player.Save
{
    
    public static class PlayerSaveService
    {
        private static string FileName = "SaveData";

        public static PlayerSaveData PlayerSaveData;
        public static PlayerSaveData GetDataInstance()
        {
            if (File.Exists(FileName))
            {
                Debug.Log(File.ReadAllText(FileName));
                return JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(FileName));
                
            }
            else
            {
                Debug.Log("Creating new");
                PlayerSaveData data = new PlayerSaveData();
                File.WriteAllText(FileName,JsonUtility.ToJson(data,true));
                return data;
            }
        }   
    

        public static bool UpdateData(PlayerSaveData data)
        {
            File.WriteAllText(FileName,JsonUtility.ToJson(data));
            return true;       
        }

        [RuntimeInitializeOnLoadMethod]

        private static void LoadDataOnStartup()
        {
            PlayerSaveData = GetDataInstance();
        }
    }
    

}