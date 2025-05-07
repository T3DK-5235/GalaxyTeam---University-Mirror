using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;

    private GameObject player;
    private GameObject followTarget;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");
    }
    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);

            if (isActive) { player.SetActive(true); followTarget.SetActive(true); }
            if (!isActive) { player.SetActive(false); followTarget.SetActive(false); }
        }
    }
}
