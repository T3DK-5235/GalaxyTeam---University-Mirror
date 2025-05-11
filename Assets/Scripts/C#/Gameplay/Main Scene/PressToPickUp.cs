using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressToPickUp : MonoBehaviour
{
    [SerializeField] private GameObject pickUpUI;

    private void OnTriggerEnter(Collider other)
    {
        pickUpUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        pickUpUI.SetActive(false);
    }
}
