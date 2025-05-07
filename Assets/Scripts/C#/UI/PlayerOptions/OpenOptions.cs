using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;

    private GameObject player;
    private GameObject followTarget;
    private CameraController cameraController;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        cameraController = followTarget.GetComponent<CameraController>();
    }
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);

            if (isActive) { player.SetActive(true); cameraController.enabled = true; }
            if (!isActive) { player.SetActive(false); cameraController.enabled = false; }
        }
    }
}
