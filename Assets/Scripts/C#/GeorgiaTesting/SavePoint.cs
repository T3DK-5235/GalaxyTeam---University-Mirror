using UnityEngine;
using System.IO;
using TMPro;

public class SavePoint : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI savingText;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SavePoint")) // If player collides with a save point
        {
            SavePlayerData(transform);
            savingText.enabled = true;
        }
    }
    public void SavePlayerData(Transform playerTransform)
    {
        PlayerSaveData saveData = new PlayerSaveData // creating new PlayerSaveData object
        {
            // saving the player's position and rotation
            posX = playerTransform.position.x,
            posY = playerTransform.position.y,
            posZ = playerTransform.position.z,
            rotX = playerTransform.rotation.x,
            rotY = playerTransform.rotation.y,
            rotZ = playerTransform.rotation.z,
            rotW = playerTransform.rotation.w
        };


        string json = JsonUtility.ToJson(saveData);
        SaveToFile(json);
    }

    private void SaveToFile(string json)
    {
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

        try
        {
            File.WriteAllText(filePath, json); // writing the save data to the JSON file
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error saving player data: " + e.Message);
        }
    }
}