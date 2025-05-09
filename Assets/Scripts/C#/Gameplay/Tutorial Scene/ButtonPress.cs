using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] private BoxCollider doorCollider;
    [SerializeField] private GameObject doorEmission;

    private BoxCollider buttonCollider;
    private Animation buttonAnimation;

    private void Awake()
    {
        buttonAnimation.GetComponent<Animation>();
        buttonCollider.GetComponent<BoxCollider>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            buttonAnimation.Play();
            buttonCollider.enabled = false;
            doorCollider.enabled = true;
            doorSequence();
        }
    }

    private IEnumerator doorSequence()
    {
        yield return new WaitForSeconds(2);
        doorEmission.SetActive(true);
    }
}
