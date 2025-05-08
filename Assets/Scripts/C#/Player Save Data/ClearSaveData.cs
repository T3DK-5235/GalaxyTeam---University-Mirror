using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;


public class ClearSaveData : MonoBehaviour // clear all save data
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            string filePath = Application.persistentDataPath + "/playerSaveData.json";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
