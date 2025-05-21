using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class MainMenuBehaviour : MonoBehaviour
{
    [SerializeField] private AudioSource UIclick;
    [SerializeField] private GameObject MainMenuCanvas;

    private VideoPlayer introVideo;
    [SerializeField] private GameObject introVideoObj;

    private VideoPlayer dialogue1Video;
    [SerializeField] private GameObject dialogue1Obj;

    [SerializeField] private AudioSource backgroundMusic; 
    [SerializeField] private AudioSource mainMenuMusic; 

    private GameObject player;
    private PlayerController playerController; // player controller script

    private GameObject followTarget;
    private CameraController cameraController; 
    private Transform playerTransform;
    private bool hasSpacePressed = false; // bool to check if space has pressed 

    // input
    private PlayerInputActions playerInputActions;
    private InputAction action;


    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;
        playerController = player.GetComponent<PlayerController>();
        //playerController.enabled = false;

        followTarget = GameObject.Find("Follow Target");
        cameraController = followTarget.GetComponent<CameraController>();
        //cameraController.enabled = false;

        introVideo = introVideoObj.GetComponent<VideoPlayer>();
        dialogue1Video = dialogue1Obj.GetComponent<VideoPlayer>();

        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        action = playerInputActions.Player.PickUp;
        action.Enable();
    }

    private void OnDisable()
    {
        action.Disable();   
    }

    public void QuitGame()
    {
        UIclick.Play();
        Application.Quit();
    }

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || action.WasPressedThisFrame()) && !hasSpacePressed)
        {
            mainMenuMusic.Stop();
            hasSpacePressed = true;
            UIclick.Play();
            SpawnPlayer();
        }

        if (!introVideo.isPlaying && introVideo.frame > 0)
        {
            introVideoObj.SetActive(false);
            dialogue1Video.Play();
            backgroundMusic.Play();
        }

        if (!dialogue1Video.isPlaying && dialogue1Video.frame > 0)
        {
            dialogue1Obj.SetActive(false);
            playerController.enabled = true;
            cameraController.enabled = true;
        }
    }

    public void SpawnPlayer()
    {
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

        if (File.Exists(filePath))
        {
            SceneManager.LoadScene("MainScene");
            playerController.enabled = true;
            cameraController.enabled = true;

            string json = File.ReadAllText(filePath);
            PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);

            Vector3 newPosition = new Vector3(saveData.posX, saveData.posY, saveData.posZ);
            Quaternion newRotation = new Quaternion(saveData.rotX, saveData.rotY, saveData.rotZ, saveData.rotW);

            Rigidbody rb = player.GetComponent<Rigidbody>();

            rb.isKinematic = true;

            playerTransform.position = newPosition;
            playerTransform.rotation = newRotation;

            rb.isKinematic = false; // Re-enable physics
        }

        else
        {
            MainMenuCanvas.SetActive(false);
            //introVideo.Play();

        }
    }

}

