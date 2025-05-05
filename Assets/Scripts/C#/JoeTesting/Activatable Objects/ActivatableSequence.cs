using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sequence : MonoBehaviour, I_Activatable
{
    [SerializeField] private List<GameObject> objectsToActivate;
    // The time between each objects activation
    [SerializeField] private float sequenceDelay;
    // The time between the objects activation and its deactivation
    [SerializeField] private float deactivationDelay;

    // If true, this sequence needs no player activation and instead starts from initial scene load
    [SerializeField] private Boolean automatic = false;

    // Used when after activation, it should only activate each object a set number of times
    [SerializeField] private Boolean temporary = false;
    [SerializeField] private int temporaryCycles;
    private int positionPtr = 0;

    public void Activate()
    {
        if (temporary == false)
        {
            InvokeRepeating("InvokeCoroutineWrapper", 1f, sequenceDelay);
        }
        else
        {
            for(int i = 0; i < objectsToActivate.Count; i++)
            {
                StartCoroutine(ActivateListObj(i));
            }
        }
        
    }

    public void Deactivate()
    {
        throw new System.NotImplementedException();
    }

    // Update is called once per frame
    void Awake()
    {
        if (automatic)
        {
            InvokeRepeating("InvokeCoroutineWrapper", 1f, sequenceDelay);
        }
    }

    private void InvokeCoroutineWrapper()
    {
        StartCoroutine(ActivateListObj(positionPtr));

        if (positionPtr == (objectsToActivate.Count - 1)) { positionPtr = 0; }
        else { positionPtr++; }
        
    }



    private IEnumerator ActivateListObj(int listIndex)
    {
        GameObject currentObj = objectsToActivate[listIndex];
        
        currentObj.GetComponent<I_Activatable>().Activate();
        yield return new WaitForSeconds(deactivationDelay);
        currentObj.GetComponent<I_Activatable>().Deactivate();
    }
        

}
