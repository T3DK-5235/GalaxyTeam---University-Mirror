using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obj_Rotate : MonoBehaviour
{
    public float rotationspeed;
    public GameObject cube;

    void Start()
    {
        
    }

    void Update()
    {
        transform.RotateAround(cube.transform.position, new Vector3(0, 1, 0), rotationspeed * Time.deltaTime);
    }
}
