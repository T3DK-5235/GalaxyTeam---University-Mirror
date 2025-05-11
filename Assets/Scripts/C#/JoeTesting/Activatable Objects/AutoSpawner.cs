using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSpawner : MonoBehaviour, I_Spawner, I_Activatable
{
    // If the player interacts with the object, who should it follow
    [SerializeField] private GameObject followReference;
    [SerializeField] private GameObject objToSpawn;
    [SerializeField] private Transform objSpawnLocation;

    private GameObject spawnedObject;

    // If it only starts auto spawning the object after being activated by a button.
    [SerializeField] Boolean buttonPrompted = false;
    [SerializeField] private float respawnRate = 1f;

    // Start is called before the first frame update
    //void Start()
    //{
    //    spawnedObjects = new Queue<GameObject>(maxSpawnObjects);  
    //}

    public void Awake()
    {
        followReference = GameObject.FindGameObjectsWithTag("Player")[0];
        // If a button activation is not needed then immediately start
        if (buttonPrompted == false) { InvokeRepeating("RespawnUpdate", 0.0f, respawnRate); }
    }

    public void RespawnUpdate()
    {
        // If an object doesn't already exist, create one
        if (spawnedObject == null)
        {        
            GameObject proxyCube = Instantiate(objToSpawn, objSpawnLocation.position, Quaternion.identity);
            proxyCube.GetComponent<ProxyController>().UpdateFollowReference(followReference);
            spawnedObject = proxyCube;
        }
    }

    public GameObject GetSpawnedObject()
    {
        return spawnedObject;
    }

    public void DestroySpawnedObject()
    {
        Debug.Log("test");
        followReference.GetComponent<PlayerController>().DestroyListItem(spawnedObject);
        //Destroy(spawnedObject);
        spawnedObject = null;

    }

    public void Activate()
    {
        // If the spawner needs activation, and the activated method is called, then start the spawning.
        if (buttonPrompted == true) 
        { 
            Debug.Log("Start Spawning");
            InvokeRepeating("RespawnUpdate", 0.0f, respawnRate); 
            // This is used to prevent multiple activations of the spawner
            buttonPrompted = false; 
        }
    }

    public void Deactivate() {}
}
