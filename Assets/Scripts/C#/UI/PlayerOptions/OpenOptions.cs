using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject followTarget;
    [SerializeField] private GameObject UICamera;

  //  private PlayerController playerController;
  //  private CameraController cameraController;

    void Start()
    {
      //  playerController = player.GetComponent<PlayerController>();
      //  cameraController = followTarget.GetComponent<CameraController>();
    }
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);

            //  if (isActive) { playerController.enabled = true; cameraController.enabled = true; }
            //  if (!isActive) { playerController.enabled = false; cameraController.enabled = false; }

            if (isActive) { player.SetActive(true); followTarget.SetActive(true); UICamera.SetActive(false); }
            if (!isActive) { player.SetActive(false); followTarget.SetActive(false); UICamera.SetActive(true); }
        }
    }
}
