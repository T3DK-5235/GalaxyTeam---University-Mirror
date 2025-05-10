using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.PlayerLoop;



public class ExtendableObject : MonoBehaviour, I_Activatable
{
    private enum extensionStates
    {
        RETRACTED,
        RETRACTING,
        EXTENDED,
        EXTENDING
    }

    private enum extensionDirection
    {
        UP,
        DOWN,
        LEFT,
        RIGHT,
        FORWARD,
        BACKWARD
    }

    [SerializeField] private float extensionLength;
    [SerializeField] private float extensionSpeed;
    [SerializeField] private GameObject extensionObj;
    [SerializeField] private extensionDirection extensionDir;
    [SerializeField] private Boolean isTemp;
    private Vector3 initialPos;
    private Vector3 extendedPos;
    private extensionStates currentState;

    public void Activate()
    {
        currentState = extensionStates.EXTENDING;
    }

    public void Deactivate()
    {
        if (isTemp) { currentState = extensionStates.RETRACTING; }
    }

    void FixedUpdate()
    {
        if (currentState == extensionStates.EXTENDING)
        {
            if (extensionObj.transform.position != extendedPos)
            {
                extensionObj.transform.position = Vector3.MoveTowards(extensionObj.transform.position, extendedPos, extensionSpeed * Time.deltaTime);
            }
            else { currentState = extensionStates.EXTENDED; }
        }
        else if (currentState == extensionStates.RETRACTING)
        {
            if (extensionObj.transform.position != initialPos)
            {
                extensionObj.transform.position = Vector3.MoveTowards(extensionObj.transform.position, initialPos, extensionSpeed * Time.deltaTime);
            }
            else { currentState = extensionStates.RETRACTED; }
        }
    }

    void Start()
    {
        initialPos = extensionObj.transform.position;
        
        // Default to extending upwards
        Vector3 extensionVector = extensionObj.transform.up;

        switch(extensionDir)
        {
            case extensionDirection.RIGHT:
                extensionVector = extensionObj.transform.right;
                break;
            case extensionDirection.LEFT:
                extensionVector = -extensionObj.transform.right;
                break;
            case extensionDirection.FORWARD:
                extensionVector = extensionObj.transform.forward;
                break;
            case extensionDirection.BACKWARD:
                extensionVector = -extensionObj.transform.forward;
                break;
            case extensionDirection.DOWN:
                extensionVector = -extensionObj.transform.up;
                break;
            default:
                break;
        }

        extendedPos = extensionObj.transform.position + (extensionVector * extensionLength);

        // Sets the intial state
        currentState = extensionStates.RETRACTED;
    }

}
