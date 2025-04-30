using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PlayerRespawn : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Respawn") // If player collides with 'death' (if they fall off)
        {
           RespawnPlayer(this.transform); // Update player's position and rotation to the last save point
        }
    }
    public void RespawnPlayer(Transform playerTransform)
    {
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

        if (File.Exists(filePath)) 
        {
            string json = File.ReadAllText(filePath);
            PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);

            CharacterController characterController = playerTransform.GetComponent<CharacterController>();

            Vector3 newPosition = new Vector3(saveData.posX, saveData.posY, saveData.posZ);
            Quaternion newRotation = new Quaternion(saveData.rotX, saveData.rotY, saveData.rotZ, saveData.rotW);
        
            characterController.enabled = false; // temporarily disabling character controller while setting new position and rotation
            playerTransform.position = newPosition;
            playerTransform.rotation = newRotation;
            characterController.enabled = true; // enabling it again after setting the new position 
        }
        else
        {
            Debug.LogWarning("No save data found");
        }
    }
}
