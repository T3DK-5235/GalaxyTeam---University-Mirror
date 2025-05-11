using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pressToDrop : MonoBehaviour
{
    [SerializeField] private GameObject dropUI;

    private void OnTriggerEnter(Collider other)
    {
        dropUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        dropUI.SetActive(false);
    }
}
