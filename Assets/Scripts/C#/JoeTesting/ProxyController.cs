using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ProxyController : MonoBehaviour
{
    // private Rigidbody rigidBody;
    // private Vector3 direction;
    // private GravityBody gravityBody;

    private int attachedObjectID;
    [SerializeField] private bool isFollowingPlayer;
    private float step;
    [SerializeField] private GameObject player;

    void Start()
    {
        isFollowingPlayer = false;
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        // 10f is the speed for testing
        //TODO create a const for speed?
        step = 100.0f * Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isFollowingPlayer)
        {   
            Debug.Log("Now Following Player : " + gameObject.name);
            // Debug.Log("follower ID: " + attachedObjectID + " and the step (speed): " + step);
            transform.position = Vector3.MoveTowards(transform.position, (player.transform.position - (player.transform.forward * (attachedObjectID * 1.05f))), step);
            transform.up = player.transform.up;
        }
        
    }

    public void FollowPlayer(GameObject target, int listIndex) 
    {
        Debug.Log("Got here");
        //Immediately move the object this script is attached to behind the player
        // - (target.transform.forward * 1f)
        this.tag = "AttachedObject";
        this.gameObject.transform.Translate(target.transform.position.normalized);
        //gameObject.GetComponent<Collider>().enabled = false;

        // Disables gravity when following the player
        this.gameObject.GetComponent<GravityBody>().ToggleGravityActiveState();
        isFollowingPlayer = true;
        // The listIndex shows how far away to position the object from the player
        attachedObjectID = listIndex;
    }
    public void DetatchFromPlayer() 
    { 
        isFollowingPlayer = false; 
        this.tag = "PlayerProxy";
        // Re-enables gravity
        this.gameObject.GetComponent<GravityBody>().ToggleGravityActiveState();
        
    }

    // Used when proxy is spawned as a prefab to 
    public void UpdateFollowReference(GameObject followReference)
    {
        player = followReference;
    }
}
