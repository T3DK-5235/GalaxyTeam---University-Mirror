using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuBehaviour : MonoBehaviour
{
    [SerializeField] private AudioSource UIclick;

    public void QuitGame()
    {
        UIclick.Play();
        Application.Quit();
    }

    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UIclick.Play();
            SceneManager.LoadScene("MainScene"); 
        }
    }

}
