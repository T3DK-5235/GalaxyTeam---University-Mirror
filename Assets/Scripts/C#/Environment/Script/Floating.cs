using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floating : MonoBehaviour
{
    public float Updownspeed = 0.2f; 
    public float Height = 1f;    

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * Updownspeed) * Height;
        transform.position = initialPosition + new Vector3(0f, y, 0f);
    }
}
