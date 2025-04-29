using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSpawner : MonoBehaviour, I_Activatable, I_Spawner
{
    // If the player interacts with the object, who should it follow
    [SerializeField] private GameObject followReference;
    [SerializeField] private GameObject objToSpawn;
    [SerializeField] private Transform objSpawnLocation;
    //the number of objects this spawner will allow to exist at the same time, usually 1.
    //[SerializeField] private int maxSpawnObjects;
    //private Queue<GameObject> spawnedObjects;
    private GameObject spawnedObject;

    // Start is called before the first frame update
    //void Start()
    //{
    //    spawnedObjects = new Queue<GameObject>(maxSpawnObjects);  
    //}

    public void Activate()
    {
        //if (spawnedObjects.Count < maxSpawnObjects)
        //{
        //    GameObject proxyCube = Instantiate(objToSpawn, objSpawnLocation.position, Quaternion.identity);
        //    spawnedObjects.Enqueue(proxyCube);
        //}
        //else
        //{
        //    // If the cap of existing objects is full, remove the oldest entry in the list and destroy the gameobject
        //    GameObject oldestObject = spawnedObjects.Peek();
        //    spawnedObjects.Dequeue();
        //    Destroy(oldestObject);

        //    GameObject proxyCube = Instantiate(objToSpawn, objSpawnLocation.position, Quaternion.identity);
        //    spawnedObjects.Enqueue(proxyCube);
        //}

        // If there is already a spawned object destroy it
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
        }

        GameObject proxyCube = Instantiate(objToSpawn, objSpawnLocation.position, Quaternion.identity);
        proxyCube.GetComponent<ProxyController>().UpdateFollowReference(followReference);
        spawnedObject = proxyCube;
    }

    public void Deactivate()
    {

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

