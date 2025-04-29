using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicButton : MonoBehaviour
{
    [SerializeField] GameObject linkedObj;
    [SerializeField] GameObject buttonObj;

    List<GameObject> currentCollidingObjects;

    void Awake()
    {
        currentCollidingObjects = new List<GameObject>();
    }

    // void OnTriggerStay()
    // {
    // }

    void OnTriggerEnter(Collider collider)
    {
        //Debug.Log("Collider name: " + collider.gameObject.tag.ToString());
        //List<GameObject> currentCollidingObjects
        
        // Collisions from either the player character, or a proxy are checked.
        // A proxy could be a cube dropping onto the 
        if (collider.gameObject.tag == "Player" ||
        collider.gameObject.tag == "PlayerProxy")
        {
            // Used to keep track of entities on the button
            currentCollidingObjects.Add(collider.gameObject);
        }

        // Only need to activate the linked object once, even if there are multiple objects pressing the button
        if (currentCollidingObjects.Count == 1) 
        {
            linkedObj.GetComponent<I_Activatable>().Activate();
        }
        
    }

    void OnTriggerExit(Collider collider)
    {
        // AttachedObject is used for when a player picks up a cube from the button
        if (collider.gameObject.tag == "Player" ||
        collider.gameObject.tag == "PlayerProxy" ||
        collider.gameObject.tag == "AttachedObject")
        {
            // Used to keep track of entities on the button
            currentCollidingObjects.Remove(collider.gameObject);
        }

        // Once no players or player proxies are on the button, deactivate it
        if (currentCollidingObjects.Count < 1) 
        {
            linkedObj.GetComponent<I_Activatable>().Deactivate();
        }
    }
}
