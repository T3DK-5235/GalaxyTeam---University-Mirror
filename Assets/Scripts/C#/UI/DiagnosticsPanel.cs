using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiagnosticsPanel : MonoBehaviour
{

    [SerializeField] private GameObject diagnosticsUI;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            diagnosticsUI.SetActive(true);
        }
    }
}
