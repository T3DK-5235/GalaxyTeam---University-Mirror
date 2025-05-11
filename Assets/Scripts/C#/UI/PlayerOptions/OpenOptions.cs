using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;

    private GameObject player;
    private GameObject followTarget;
    private CameraController cameraController;
    private PlayerController playerController;
    

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        cameraController = followTarget.GetComponent<CameraController>();
        playerController = player.GetComponent<PlayerController>();
    }
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);

            if (isActive) { playerController.enabled = true; cameraController.enabled = true; }
            if (!isActive) { playerController.enabled = false; cameraController.enabled = false; }
        }
    }
}
