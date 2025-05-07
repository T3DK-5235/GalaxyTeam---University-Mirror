using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerCrash : MonoBehaviour // script that controls the button triggering the crash 
{

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            ShipCrash();
        }
    }
    private void ShipCrash()
    {
        SceneManager.LoadScene("MainScene");
    }
}
