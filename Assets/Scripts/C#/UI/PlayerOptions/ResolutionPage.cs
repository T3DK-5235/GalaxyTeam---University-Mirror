using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public enum ScreenMode
{
    Windowed,
    Fullscreen,
    Borderless
}

public class ResolutionPage : MonoBehaviour
{
   [SerializeField] private GameObject settingsCanvas;
   [SerializeField] private GameObject resolutionCanvas;
   private ScreenMode selectedScreenMode = ScreenMode.Fullscreen; // default
   private const string ScreenModeKey = "ScreenMode"; // playerprefs key 
    void Start()
    {
        LoadSettings(); 
    }

    public void BackButton()
    {
        resolutionCanvas.SetActive(false);
        settingsCanvas.SetActive(true);
    }

    public void SetFullscreen()  { selectedScreenMode = ScreenMode.Fullscreen; }
    public void SetWindowed()    { selectedScreenMode = ScreenMode.Windowed; }
    public void SetBorderless()  { selectedScreenMode = ScreenMode.Borderless; }

    public void ApplySettings()
    {
        switch (selectedScreenMode)
        {
            case ScreenMode.Fullscreen:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case ScreenMode.Windowed:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            case ScreenMode.Borderless:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
        }

        Screen.fullScreen = (selectedScreenMode != ScreenMode.Windowed);

        // save to playerprefs
        PlayerPrefs.SetInt(ScreenModeKey, (int)selectedScreenMode);
        PlayerPrefs.Save();

        Debug.Log(selectedScreenMode);
    }
    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey(ScreenModeKey))
        {
            selectedScreenMode = (ScreenMode)PlayerPrefs.GetInt(ScreenModeKey);

            ApplySettings();
        }
    }
}