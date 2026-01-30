using UnityEngine;
using Unity.Audio;

public class MainMenu : MonoBehaviour
{

    private void Start()
    {
        MusicManager.Instance.PlayMusic("MainMenu");
    }

    public void Play()
    {
        // LevelManager.Instance.LoadScene("Forest");
        MusicManager.Instance.PlayMusic("Forest");

    }

    public void Quit()
    {
        Application.Quit();
    }

    public void UpdateMusicVolume(float volume)
    {
        // audioMixer.SetFloat("MusicVolume", volume);
    }

    public void UpdateSoundVolume(float volume)
    {
        // audioMixer.SetFloat("SFXVolume", volume);
    }

    public void SaveVolume()
    {
        // audioMixer.GetFloat("MusicVolume", out float musicVolume);
        // PlayerPrefs.SetFloat("MusicVolume", musicVolume);

        // audioMixer.GetFloat("SFXVolume", out float sfxVolume);
        // PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
    }

    public void LoadVolume()
    {
        // musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        // sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume");
    }
}
