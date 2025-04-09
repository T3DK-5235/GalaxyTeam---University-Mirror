using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicKillzone : MonoBehaviour
{
    void OnTriggerEnter(Collider collider)
    {
        //TODO hook up player destruction once checkpoints are integrated

        //TODO figure out how best to remove gameobject from spawner list from here?
        //if (collider.gameObject.tag == "Player" ||
        //collider.gameObject.tag == "PlayerProxy")
        if (collider.gameObject.tag == "PlayerProxy")
        {
            Destroy(collider.gameObject);
        }  
    }
}
