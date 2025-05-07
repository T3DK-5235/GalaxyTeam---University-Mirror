using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;
    [SerializeField] private GameObject player; 

    private PlayerController playerController;

    void Start()
    {
        playerController = player.GetComponent<PlayerController>();
    }
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);

            if (isActive) { playerController.enabled = false; }
            if (!isActive) { playerController.enabled = true; }
        }
    }
}
