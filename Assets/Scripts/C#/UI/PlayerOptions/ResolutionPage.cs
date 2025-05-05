using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public enum ScreenMode
{
    Windowed,
    Fullscreen,
    Borderless
}

public class ResolutionPage : MonoBehaviour
{
   [SerializeField] private AudioSource UIclick;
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
        UIclick.Play();
        resolutionCanvas.SetActive(false);
        settingsCanvas.SetActive(true);
    }

    public void SetFullscreen()  { selectedScreenMode = ScreenMode.Fullscreen; UIclick.Play(); }
    public void SetWindowed()    { selectedScreenMode = ScreenMode.Windowed; UIclick.Play(); }
    public void SetBorderless()  { selectedScreenMode = ScreenMode.Borderless; UIclick.Play(); }

    public void ApplySettings()
    {
        UIclick.Play();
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