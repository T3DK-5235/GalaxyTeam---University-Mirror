using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicDoor : MonoBehaviour, I_Activatable
{
    public void Activate()
    {
        Debug.Log("Activated");
    }

    public void Deactivate()
    {
        Debug.Log("Deactivated");
    }

    void Awake()
    {
        
    }
}
