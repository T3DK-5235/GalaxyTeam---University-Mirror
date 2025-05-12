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

// player and follow target
    private Transform playerTransform;
    private GameObject player;
    private Rigidbody rb;
    private GameObject followTarget;
    private CameraController cameraController; 
    private PlayerController playerController;

    // Main settings page

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        playerTransform = player.transform;

        followTarget = GameObject.Find("Follow Target");
        cameraController = followTarget.GetComponent<CameraController>();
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

            Vector3 newPosition = new Vector3(saveData.posX, saveData.posY, saveData.posZ);
            Quaternion newRotation = new Quaternion(saveData.rotX, saveData.rotY, saveData.rotZ, saveData.rotW);

            rb = player.GetComponent<Rigidbody>();

            rb.isKinematic = true; 
    
            playerTransform.position = newPosition;
            playerTransform.rotation = newRotation; 

            rb.isKinematic = false; // Re-enable physics
            cameraController.enabled = true;
            playerController.enabled = true; 
        }

        settingsCanvas.SetActive(false);
    }

    public void MainMenu()
    {
        UIclick.Play();
        SceneManager.LoadScene("MainMenu_InsideShip"); 
    }

    public void BackButton()
    {
        playerController.enabled = true;
        cameraController.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
        UIclick.Play();
        settingsCanvas.SetActive(false);
    }

    
}
