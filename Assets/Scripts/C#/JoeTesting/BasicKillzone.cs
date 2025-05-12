using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BasicKillzone : MonoBehaviour
{
    //Typically killzones will be used to destroy objects from specific spawners
    [SerializeField] List<GameObject> relevantSpawners;

    void OnTriggerEnter(Collider collider)
    {
        Debug.Log("Found thing");
        //TODO hook up player destruction once checkpoints are integrated

        //TODO figure out how best to remove gameobject from spawner list from here?
        //if (collider.gameObject.tag == "Player" ||
        //collider.gameObject.tag == "PlayerProxy")
        if (collider.gameObject.tag == "PlayerProxy" ||
        collider.gameObject.tag == "AttachedObject")
        {
            // For each of the queues with objects in
            for (int i = 0; i < relevantSpawners.Count; i++)
            {
                Debug.Log("Found thing to destroy");
                // Get the relevant spawning script from the spawner
                I_Spawner spawningScript = relevantSpawners[i].GetComponent<I_Spawner>();
                // Check if the object spawned by that spawner has a collider matching the collider intersecting with the killzone
                if (spawningScript.GetSpawnedObject().GetComponent<Collider>() == collider)
                {
                    spawningScript.DestroySpawnedObject();
                }
            }
        }  
    }
}
