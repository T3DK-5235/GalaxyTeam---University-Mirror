using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialSwapper : MonoBehaviour, I_Activatable
{
    [SerializeField] private PhysicMaterial initialMaterial;
    [SerializeField] private PhysicMaterial changedMaterial;
    [SerializeField] private GameObject objWithMaterial;
    [SerializeField] private Boolean isTemporary;
    [SerializeField] private Boolean removeMaterial;
    private Boolean initialActive;

    void Start()
    {
        Boolean initialActive = true;
    }

    public void Activate()
    {
        Debug.Log("Got Here First");
        SwapActiveMaterial();
        if (isTemporary == false) { gameObject.SetActive(false); }
    }

    public void Deactivate()
    {
        if (isTemporary == true) { SwapActiveMaterial(); }
    }

    private void SwapActiveMaterial()
    {
        initialActive = !initialActive;

        // if (initialActive == false && removeMaterial == true) { 
        //     Debug.Log("Got Here");
        //     objWithMaterial.GetComponent<Collider>().material.dynamicFriction = 0.6f; 
        //     objWithMaterial.GetComponent<Collider>().material.staticFriction = 0.6f; 
        //     }
        // else if (initialActive == false && removeMaterial == false) { objWithMaterial.GetComponent<Collider>().material = changedMaterial; }
        // else { objWithMaterial.GetComponent<Collider>().material = initialMaterial; }
        
    }
}
