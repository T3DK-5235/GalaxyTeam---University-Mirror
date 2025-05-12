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
    private bool optionsOpen = false;
    

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        cameraController = followTarget.GetComponent<CameraController>();
        playerController = player.GetComponent<PlayerController>();

        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            optionsOpen = !optionsOpen;

            optionsCanvas.SetActive(optionsOpen);

            playerController.enabled = !optionsOpen;
            cameraController.enabled = !optionsOpen;

            if (optionsOpen)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
}