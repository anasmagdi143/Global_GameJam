using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject pauseMenuUI; // Drag your Panel object here

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu"; // Exact name of your menu scene

    // We make this static so other scripts can check if we are paused
    public static bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false); // Hide the menu
        Time.timeScale = 1f;          // Unfreeze time (Normal speed)
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);  // Show the menu
        Time.timeScale = 0f;          // Freeze time (Game stops)
        isPaused = true;
    }

    public void LoadMainMenu()
    {
        // IMPORTANT: Always reset time before loading another scene,
        // otherwise the next scene will start frozen!
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}