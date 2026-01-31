using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Dropdown displayDropdown;

    // We use this to store the TRUE monitor capability
    private Resolution maxResolution;

    void Start()
    {
        // 1. Find the BIGGEST resolution the monitor supports
        // We loop through all supported options to find the best one
        Resolution[] allResolutions = Screen.resolutions;
        maxResolution = allResolutions[0];

        for (int i = 0; i < allResolutions.Length; i++)
        {
            if (allResolutions[i].width > maxResolution.width)
            {
                maxResolution = allResolutions[i];
            }
        }

        // 2. Setup the dropdown
        displayDropdown.ClearOptions();
        List<string> options = new List<string> { "Fullscreen", "Windowed", "Small Window" };
        displayDropdown.AddOptions(options);

        // Default to Fullscreen (Option 0)
        displayDropdown.value = 0;
        displayDropdown.RefreshShownValue();

        // 3. FORCE the game to look good immediately on launch
        SetDisplayMode(0);
    }

    public void SetDisplayMode(int index)
    {
        switch (index)
        {
            case 0: // FULLSCREEN (Max Quality)
                Screen.SetResolution(maxResolution.width, maxResolution.height, true);
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;

            case 1: // WINDOWED (Standard HD)
                // We set it to a standard comfortable size (e.g. 1280x720 or slightly smaller than max)
                // If max is 1080p, we make windowed slightly smaller so bars don't get cut off
                int windowWidth = (int)(maxResolution.width * 0.75f);
                int windowHeight = (int)(maxResolution.height * 0.75f);

                Screen.SetResolution(windowWidth, windowHeight, false);
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;

            case 2: // SMALL WINDOW (Half Size)
                int smallWidth = maxResolution.width / 2;
                int smallHeight = maxResolution.height / 2;

                Screen.SetResolution(smallWidth, smallHeight, false);
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    // Keep your volume logic here if you have it
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}