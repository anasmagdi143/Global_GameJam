using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    [Header("Settings")]
    public string gameSceneName = "Forest";

    [Header("Menu Objects")]
    public GameObject settingsWindow; // Drag your 'Settings Menu' Canvas here
    public GameObject menuContainer;  // Drag your 'Menu Buttons' parent object here

    void Update()
    {
        // 1. Safety Check: If Settings is open, stop listening for sprite clicks
        if (settingsWindow != null && settingsWindow.activeSelf)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            DetectClick();
        }
    }

    void DetectClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.name == "play_gamejam")
            {
                SceneManager.LoadScene(gameSceneName);
            }
            else if (hit.collider.name == "exit_gamejam")
            {
                Application.Quit();
            }
            else if (hit.collider.name == "settings_gamejam")
            {
                // OPEN Settings, HIDE Menu
                if (settingsWindow != null) settingsWindow.SetActive(true);
                if (menuContainer != null) menuContainer.SetActive(false);
            }
        }
    }

    // Link this function to your UI "Back" button
    public void CloseSettings()
    {
        // CLOSE Settings, SHOW Menu
        if (settingsWindow != null) settingsWindow.SetActive(false);
        if (menuContainer != null) menuContainer.SetActive(true);
    }
}