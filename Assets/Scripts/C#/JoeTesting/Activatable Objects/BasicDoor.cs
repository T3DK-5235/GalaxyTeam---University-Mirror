using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicDoor : MonoBehaviour, I_Activatable
{
    [SerializeField] private int movement = 2; 
    public void Activate()
    {
        Debug.Log("Activated");
        this.transform.Translate(new Vector3(0, 0, movement));
    }

    public void Deactivate()
    {
        Debug.Log("Deactivated");
        this.transform.Translate(new Vector3(0, 0, (movement * -1)));
    }

    void Awake()
    {
        
    }
}
