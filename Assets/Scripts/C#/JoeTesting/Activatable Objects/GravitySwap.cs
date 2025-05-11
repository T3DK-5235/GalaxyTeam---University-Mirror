using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravitySwap : MonoBehaviour, I_Activatable
{
    [SerializeField] private Boolean isTemporary = false;
    [SerializeField] private List<GameObject> initialState;
    [SerializeField] private List<GameObject> changedState; 
    private Boolean initialActive = true;
    public void Activate()
    {
        //Debug.Log("Activated");
        SwapActiveGroup();
        // Prevent self from being reactivated
        if (isTemporary == false) { gameObject.SetActive(false); }
    }

    public void Deactivate()
    {
        //Debug.Log("Deactivated");
        // If the gravity swap is only meant whilst user is on the button
        // This swaps the state when the user steps off the button too
        if (isTemporary == true) { SwapActiveGroup(); }
    }

    private void SwapActiveGroup()
    {
        initialActive = !initialActive;
        for (int i = 0; i < initialState.Count; i++) { initialState[i].SetActive(initialActive); }
        for (int j = 0; j < changedState.Count; j++) { changedState[j].SetActive(!initialActive); }
    }

}
