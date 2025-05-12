using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryChargePad : MonoBehaviour
{
    [SerializeField] GameObject PoweredBatterySpawner;
    private Transform storedPosition;

    void OnTriggerStay(Collider collider)
    {
        Debug.Log("Collider Collided : " + collider.gameObject.name);
        // Checks if the object is an unpowered battery not currently attached to the player.
        if (collider.gameObject.name == "battery(Clone)" && collider.gameObject.tag != "AttachedObject")
        {
            Debug.Log(collider.gameObject.name);
            // The position of where the empty battery is
            storedPosition = collider.gameObject.transform;
            Destroy(collider.gameObject);

            // Used to activate a spawner for powered batteries
            PoweredBatterySpawner.GetComponent<I_Activatable>().Activate();
        }
    }
}
