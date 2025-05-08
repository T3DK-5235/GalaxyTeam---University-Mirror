using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TriggerCrash : MonoBehaviour // script that controls the intro scene gameplay 
{

    private VideoPlayer dialogue3Video;
    [SerializeField] private GameObject dialogue3Obj;

    private void Awake()
    {
        dialogue3Video = dialogue3Obj.GetComponent<VideoPlayer>();

        Debug.Log(dialogue3Video.frameCount); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            dialogue3Video.Play();
        }
    }

    void Update()
    {
        if (dialogue3Video.isPlaying && dialogue3Video.frame == (long)dialogue3Video.frameCount || dialogue3Video.frame == 804)
        {
            dialogue3Obj.SetActive(false);
            gameObject.GetComponent<SphereCollider>().enabled = false;
        }
    }


}
