using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class SettingsPage : MonoBehaviour
{
    [SerializeField] private AudioSource UIclick;
    [SerializeField] private GameObject settingsCanvas;
    [SerializeField] private GameObject resolutionCanvas;
   // [SerializeField] private Transform playerTransform;

    private Transform playerTransform;

    // Main settings page

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;
    }
    public void ResolutionOptions()
    {
        UIclick.Play();
        settingsCanvas.SetActive(false);
        resolutionCanvas.SetActive(true);
    }

    public void LoadSave()
    {
        UIclick.Play();
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

         if (File.Exists(filePath)) 
        {
            string json = File.ReadAllText(filePath);
            PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);

            CharacterController characterController = playerTransform.GetComponent<CharacterController>();

            Vector3 newPosition = new Vector3(saveData.posX, saveData.posY, saveData.posZ);
            Quaternion newRotation = new Quaternion(saveData.rotX, saveData.rotY, saveData.rotZ, saveData.rotW);

            Rigidbody rb = playerTransform.GetComponent<Rigidbody>();

            rb.isKinematic = true; 
    
            playerTransform.position = newPosition;
            playerTransform.rotation = newRotation; 

            rb.isKinematic = false; // Re-enable physics
        }

        settingsCanvas.SetActive(false);
    }

    public void MainMenu()
    {
        UIclick.Play();
        SceneManager.LoadScene("MainMenu"); 
    }

    public void BackButton()
    {
        UIclick.Play();
        settingsCanvas.SetActive(false);
    }

    
}
