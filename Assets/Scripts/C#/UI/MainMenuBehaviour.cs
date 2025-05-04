using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuBehaviour : MonoBehaviour
{

    public void QuitGame()
    { 
       Application.Quit();
    }

    void Update()
    { 
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("MainScene"); 
        }
    }

}
