using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSpawner : MonoBehaviour, I_Spawner
{
    [SerializeField] private GameObject objToSpawn;
    [SerializeField] private Transform objSpawnLocation;
    //the number of objects this spawner will allow to exist at the same time, usually 1.
    //[SerializeField] private int maxSpawnObjects;
    //private Queue<GameObject> spawnedObjects;
    private GameObject spawnedObject;

    [SerializeField] private float respawnRate = 1f;

    // Start is called before the first frame update
    //void Start()
    //{
    //    spawnedObjects = new Queue<GameObject>(maxSpawnObjects);  
    //}

    public void Awake()
    {
        InvokeRepeating("RespawnUpdate", 0.0f, respawnRate);
    }

    public void RespawnUpdate()
    {
        // If an object doesn't already exist, create one
        if (spawnedObject == null)
        {
            GameObject proxyCube = Instantiate(objToSpawn, objSpawnLocation.position, Quaternion.identity);
            spawnedObject = proxyCube;
        }
    }

    public GameObject GetSpawnedObject()
    {
        return spawnedObject;
    }

    public void DestroySpawnedObject()
    {
        Destroy(spawnedObject);
        spawnedObject = null;
    }
}
