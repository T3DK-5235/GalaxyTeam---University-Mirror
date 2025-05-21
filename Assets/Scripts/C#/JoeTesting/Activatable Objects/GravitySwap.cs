using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravitySwap : MonoBehaviour, I_Activatable
{
    [SerializeField] private Boolean isTemporary = false;
    [SerializeField] private Boolean deactivateObject = false;
    [SerializeField] private Boolean swapPriority = false;
    [SerializeField] private List<GameObject> initialState;
    [SerializeField] private List<GameObject> changedState; 
    private Boolean initialActive = true;
    public void Activate()
    {
        //Debug.Log("Activated");
        SwapActiveGroup();
        // Prevent self from being reactivated
        if (deactivateObject == true) { gameObject.SetActive(false); }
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
    //     int initialPriority = initialState[0].GetComponent<GravityArea>().GetPriority();
    //     int changedPriority = changedState[0].GetComponent<GravityArea>().GetPriority();
    //     Debug.Log("InitialPriorty : " + initialPriority);
    //     Debug.Log("changedPriority : " + changedPriority);
    //     //for (int i = 0; i < initialState.Count; i++) { initialPriority = initialState[0].GetComponent<GravityArea>().GetPriority(); }
    //    // for (int j = 0; j < changedState.Count; j++) { changedPriority = changedState[0].GetComponent<GravityArea>().GetPriority(); }

    //     initialActive = !initialActive;
    //     for (int i = 0; i < initialState.Count; i++) 
    //     { 
    //         Debug.Log("Initial Priorty Base : " + initialState[0].GetComponent<GravityArea>().GetPriority());
    //         initialState[0].GetComponent<GravityArea>().SetPriority(changedPriority);
    //         Debug.Log("changed Priority base : " + initialState[0].GetComponent<GravityArea>().GetPriority());
    //         initialState[i].SetActive(initialActive);
    //     }
    //     for (int j = 0; j < changedState.Count; j++) 
    //     { 
    //         initialState[0].GetComponent<GravityArea>().SetPriority(initialPriority);
    //         changedState[j].SetActive(!initialActive);
    //     }

        initialActive = !initialActive;
        for (int i = 0; i < initialState.Count; i++) 
        { 
            Debug.Log("initial active 1: " + initialActive);
            initialState[i].SetActive(initialActive);
        }
        for (int j = 0; j < changedState.Count; j++) 
        { 
            Debug.Log("initial active 2: " + !initialActive);
            changedState[j].SetActive(!initialActive);
        }
    }

}
