using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



[RequireComponent(typeof(Rigidbody))]

public class GravityBody : MonoBehaviour
{
    [SerializeField] private GameObject followObject;
    private static float GRAVITY_FORCE = 800;
    [SerializeField] private bool gravityIsActive = true;

    public Vector3 GravityDirection
    {
        get
        {
            if (gravityAreas.Count == 0) 
            {
                return Vector3.zero;
            }
            gravityAreas.Sort((area1, area2) => area1.Priority.CompareTo(area2.Priority));
            return gravityAreas.Last().GetGravityDirection(this).normalized;
        }
    }

    private Rigidbody rigidbody;
    private List<GravityArea> gravityAreas;

    void Start()
    {
        rigidbody = transform.GetComponent<Rigidbody>();
        gravityAreas = new List<GravityArea>();

        if (gameObject.tag != "Player") { followObject = null; }
    }
    
    void FixedUpdate()
    {
        if (gravityIsActive)
        {
            rigidbody.AddForce(GravityDirection * (GRAVITY_FORCE * Time.fixedDeltaTime), ForceMode.Acceleration);
        }

        Quaternion upRotation = Quaternion.FromToRotation(transform.up, -GravityDirection);
        Quaternion newRotation;

        if (gameObject.tag == "Player")
        {
            Quaternion cameraForward = Quaternion.FromToRotation(transform.forward, followObject.transform.forward);
            newRotation = Quaternion.Slerp(rigidbody.rotation, upRotation * cameraForward * rigidbody.rotation, Time.fixedDeltaTime * 3f);
        }
        else
        {
            newRotation = Quaternion.Slerp(rigidbody.rotation, upRotation * rigidbody.rotation, Time.fixedDeltaTime * 3f);
        }
        //Quaternion cameraForward = Quaternion.FromToRotation(transform.forward, followObject.transform.forward);
        //Quaternion newRotation = Quaternion.Slerp(rigidbody.rotation, upRotation * cameraForward * rigidbody.rotation, Time.fixedDeltaTime * 3f);
        rigidbody.MoveRotation(newRotation);
    }

    public void AddGravityArea(GravityArea gravityArea)
    {
        gravityAreas.Add(gravityArea);
    }

    public void RemoveGravityArea(GravityArea gravityArea)
    {
        gravityAreas.Remove(gravityArea);
    }

    public void ToggleGravityActiveState()
    {
        if (gravityIsActive == true) {gravityIsActive = false; }
        else {gravityIsActive = true; }
    }
}
