using UnityEngine;
using UnityEngine.UI; // Required for UI elements like Sliders
using TMPro; // Required for TextMeshPro Dropdowns
using System.Collections.Generic; // Required for Lists

public class SettingsMenu : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Dropdown resolutionDropdown;

    private Resolution[] resolutions;

    void Start()
    {
        // --- RESOLUTION SETUP ---
        // 1. Get all available screen resolutions for this computer
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions(); // Clear placeholder options (Option A, B, C)

        // 2. Create a list of strings to show in the dropdown
        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            // Check if this resolution matches what the game is currently using
            if (resolutions[i].width == Screen.width &&
                resolutions[i].height == Screen.height)
            {
                currentResolutionIndex = i;
            }
        }

        // 3. Add these options to the dropdown and set the default value
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    // --- VOLUME LOGIC ---
    // Link this to your Slider
    public void SetVolume(float volume)
    {
        // Sets the global game volume (0.0 to 1.0)
        AudioListener.volume = volume;
    }

    // --- RESOLUTION LOGIC ---
    // Link this to your Dropdown
    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];

        // Change the resolution but keep the current fullscreen mode
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
}