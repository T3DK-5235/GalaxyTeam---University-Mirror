using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenOptions : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;
     void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = optionsCanvas.activeSelf;
            optionsCanvas.SetActive(!isActive);
        }
    }
}
