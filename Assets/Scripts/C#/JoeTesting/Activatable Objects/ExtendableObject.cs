using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ExtendableObject : MonoBehaviour, I_Activatable
{
    private enum extensionStates
    {
        RETRACTED,
        RETRACTING,
        EXTENDED,
        EXTENDING
    }

    [SerializeField] private float extensionLength;
    [SerializeField] private float extensionSpeed;
    [SerializeField] private GameObject extensionObj;
    private Vector3 initialPos;
    private Vector3 extendedPos;
    private extensionStates currentState;

    public void Activate()
    {
        currentState = extensionStates.EXTENDING;
    }

    public void Deactivate()
    {
        currentState = extensionStates.RETRACTING;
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
        extendedPos = extensionObj.transform.position + (extensionObj.transform.up * extensionLength);

        // Sets the intial state
        currentState = extensionStates.RETRACTED;
    }

}
