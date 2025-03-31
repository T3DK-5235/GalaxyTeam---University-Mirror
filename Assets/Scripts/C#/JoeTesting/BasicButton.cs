using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicButton : MonoBehaviour
{
    [SerializeField] GameObject linkedObj;
    [SerializeField] GameObject buttonObj;

    void Awake()
    {
        
    }

    // void OnTriggerStay()
    // {
    // }

    void OnTriggerEnter(Collider collider)
    {
        Debug.Log("Collider name: " + collider.gameObject.tag.ToString());
        if (collider.gameObject.tag == "Player") {
            linkedObj.GetComponent<I_Activatable>().Activate();
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.tag == "Player") {
            linkedObj.GetComponent<I_Activatable>().Deactivate();
        }
    }
}
