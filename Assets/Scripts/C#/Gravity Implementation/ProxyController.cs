using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ProxyController : MonoBehaviour
{
    // private Rigidbody rigidBody;
    // private Vector3 direction;
    // private GravityBody gravityBody;

    int attachedObjectID;
    private bool isFollowingPlayer;
    private float step;
    [SerializeField] private GameObject player;

    void Start()
    {
        isFollowingPlayer = false;
        // 10f is the speed for testing
        //TODO create a const for speed?
        step = 30.0f * Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isFollowingPlayer)
        {
            transform.position = Vector3.MoveTowards(transform.position, (player.transform.position - (player.transform.forward * (attachedObjectID * 2f))), step);  
        }
        
    }

    public void FollowPlayer(GameObject target, int listIndex) 
    { 
        //Immediately move the object this script is attached to behind the player
        // - (target.transform.forward * 1f)
        this.tag = "AttachedObject";
        this.gameObject.transform.Translate(target.transform.position.normalized);

        // Disables gravity when following the player
        this.gameObject.GetComponent<GravityBody>().ToggleGravityActiveState();
        isFollowingPlayer = true;
        // The listIndex shows how far away to position the object from the player
        attachedObjectID = listIndex;
    }
    void DetatchFromPlayer() 
    { 
        // Re-enables gravity
        this.gameObject.GetComponent<GravityBody>().ToggleGravityActiveState();
        isFollowingPlayer = false; 
        this.tag = "PlayerProxy";
    }
}
