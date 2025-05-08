using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine.Video;

public class MainMenuBehaviour : MonoBehaviour
{
    [SerializeField] private AudioSource UIclick;
    [SerializeField] private GameObject MainMenuCanvas;

    private VideoPlayer introVideo;
    [SerializeField] private GameObject introVideoObj;

    private VideoPlayer dialogue1Video;
    [SerializeField] private GameObject dialogue1Obj;

    private GameObject player;
    private PlayerController playerController; // player controller script
    private Transform playerTransform;
    private bool hasSpacePressed = false; // bool to check if space has pressed 

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;
        playerController = player.GetComponent<PlayerController>();
        playerController.enabled = false;

        introVideo = introVideoObj.GetComponent<VideoPlayer>();
        dialogue1Video = dialogue1Obj.GetComponent<VideoPlayer>();
    }

    public void QuitGame()
    {
        UIclick.Play();
        Application.Quit();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !hasSpacePressed)
        {
            hasSpacePressed = true;
            UIclick.Play();
            SpawnPlayer();
        }

        if (introVideo.frame == (long)introVideo.frameCount || introVideo.frame == 999)
        {
            introVideoObj.SetActive(false);
            dialogue1Video.Play();
        }

        if (dialogue1Video.frame == (long)dialogue1Video.frameCount || dialogue1Video.frame == 645)
        {
            dialogue1Obj.SetActive(false);
            playerController.enabled = true;
        }
    }

    public void SpawnPlayer()
    {
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

        if (File.Exists(filePath))
        {
            SceneManager.LoadScene("MainScene");
            playerController.enabled = true;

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
            introVideo.Play();

        }
    }

}

