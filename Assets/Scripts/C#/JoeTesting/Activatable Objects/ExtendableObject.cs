using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtendableObject : MonoBehaviour, I_Activatable
{
    [SerializeField] float extensionLength;
    [SerializeField] GameObject extensionObj;
    public void Activate()
    {
        throw new System.NotImplementedException();
    }

    public void Deactivate()
    {
        throw new System.NotImplementedException();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
