using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.WSA;

public class ScreenShot : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
            Capture();
    }

    private void Capture()
    {
        string dir = Path.Combine(UnityEngine.Application.persistentDataPath, "ScreenShots");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string filename = $"screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = Path.Combine(dir, filename);

        ScreenCapture.CaptureScreenshot(path);
        Debug.Log($"Screenshot saved to: {path}");
    }
}
