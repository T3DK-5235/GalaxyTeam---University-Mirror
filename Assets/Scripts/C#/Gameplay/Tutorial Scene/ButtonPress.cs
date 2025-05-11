using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] private BoxCollider doorCollider;
    [SerializeField] private GameObject doorEmission;
    [SerializeField] private GameObject doorCamera;
    [SerializeField] private AudioSource buttonPress;
    [SerializeField] private AudioSource exitDing;
    private GameObject followTarget; 
    private BoxCollider buttonCollider;

    private void Awake()
    {
        buttonCollider = GetComponent<BoxCollider>();
        followTarget = GameObject.Find("Follow Target");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            buttonPress.Play();
            doorCollider.enabled = true;
            followTarget.SetActive(false);
            doorCamera.SetActive(true);
            StartCoroutine(doorSequence());
        }
    }

    private IEnumerator doorSequence()
    {
        yield return new WaitForSeconds(1);

        doorEmission.SetActive(true);
        exitDing.Play();

        yield return new WaitForSeconds(2);

        followTarget.SetActive(true);
        doorCamera.SetActive(false);
        buttonCollider.enabled = false;
    }
}
