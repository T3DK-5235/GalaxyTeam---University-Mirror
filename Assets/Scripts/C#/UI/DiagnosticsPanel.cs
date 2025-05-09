using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiagnosticsPanel : MonoBehaviour
{

    [SerializeField] private GameObject diagnosticsUI;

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
        if (Input.GetKeyDown(KeyCode.R))
        {
            bool isActive = diagnosticsUI.activeSelf;
            diagnosticsUI.SetActive(!isActive);

            if (isActive) { player.SetActive(true); cameraController.enabled = true; }
            if (!isActive) { player.SetActive(false); cameraController.enabled = false; }
        }
    }
}
