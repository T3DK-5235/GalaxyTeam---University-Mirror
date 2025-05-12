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
            List<GravityArea> activeGravityAreas = new List<GravityArea>();
            
            if (gravityAreas.Count == 0) { return Vector3.zero; }
            //gravityAreas.Sort((area1, area2) => area1.Priority.CompareTo(area2.Priority));
            //gravityAreas.Sort((area1, area2) => area2.GetPriority().CompareTo(area1.GetPriority()));

            //Debug.Log("current gravity areas: " + gravityAreas.Count);
            for (int i = 0; i < gravityAreas.Count; i++)
            {
                //Debug.Log("Got here with collider that is : " + gravityAreas[i].gameObject.active.ToString());
                Debug.DrawLine(gravityAreas[i].transform.position, followObject.transform.position, Color.blue);


                if (gravityAreas[i].gameObject.active == true)
                {
                    //Debug.Log("Got here too");
                    activeGravityAreas.Add(gravityAreas[i]);
                    //return gravityAreas[i].GetGravityDirection(this).normalized;
                }

            }
            
            //Debug.Log("Gravity Area is inactive");
            if (activeGravityAreas.Count == 0) { return Vector3.zero; }

            gravityAreas.Sort((area1, area2) => area1.GetPriority().CompareTo(area2.GetPriority()));
            return activeGravityAreas.Last().GetGravityDirection(this).normalized;
            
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
            //Vector3 newForward = new Vector3(followObject.transform.forward.x, 0, followObject.transform.forward.z);
            Quaternion cameraForward = Quaternion.FromToRotation(transform.forward, followObject.transform.forward);
            newRotation = Quaternion.Slerp(rigidbody.rotation, upRotation * cameraForward * rigidbody.rotation, Time.fixedDeltaTime * 3f);
        }
        else
        {
            newRotation = Quaternion.Slerp(rigidbody.rotation, upRotation * rigidbody.rotation, Time.fixedDeltaTime * 3f);
        }
        
        rigidbody.MoveRotation(newRotation);
    }

    public void AddGravityArea(GravityArea gravityArea)
    {
        bool alreadyExists = false;
        foreach(GravityArea area in gravityAreas)
        {
            if (area.gameObject == gravityArea.gameObject) { alreadyExists = true; }
        }

        if (alreadyExists == false) { gravityAreas.Add(gravityArea); }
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
