using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.IO;

public class EndCredits : MonoBehaviour
{
    // check if player has battery ADD

    // end credits video
    private VideoPlayer endVideo;
    [SerializeField] private GameObject endVideoObj;
    [SerializeField] private AudioSource backgroundMusic; 

    // player and follow target 
    [SerializeField] private GameObject OtherCamera; // secondary camera 
    private GameObject player;
    private PlayerController playerController;
    private bool hasBattery;
    private GameObject followTarget;

     void Awake()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");
        playerController = player.GetComponent<PlayerController>();

        endVideo = endVideoObj.GetComponent<VideoPlayer>();
    }

    
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasBattery = playerController.HasChargedBattery();

            if (hasBattery)
            {
                DialogueSequence();
            }
        }
    }

    private void DialogueSequence()
    {
        backgroundMusic.Stop();
        OtherCamera.SetActive(true);
        followTarget.SetActive(false);
        player.SetActive(true);
        endVideo.Play();
    }

     void Update()
    {
        if (!endVideo.isPlaying && endVideo.frame > 0)
        {
            SceneManager.LoadScene("MainMenu_InsideShip");

            string filePath = Application.persistentDataPath + "/playerSaveData.json";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
