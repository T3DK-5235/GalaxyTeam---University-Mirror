using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float roatationspeed;


    private void Start()
    {

    }

    void Update()
    {
        transform.Rotate(new Vector3(0, roatationspeed, 0));
    }
}
