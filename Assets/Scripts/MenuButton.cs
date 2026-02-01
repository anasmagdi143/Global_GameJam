using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    [Header("Settings")]
    public string gameSceneName = "Forest";

    [Header("Menu Objects")]
    public GameObject settingsWindow;
    public GameObject menuContainer;

    [Header("Leaf Settings")]
    public GameObject leafSelector;
    public float padding = 1.5f; // Distance from the LEFT edge of the text
    public float rotationSpeed = 200f; // Speed of the spin

    void Update()
    {
        // Hide leaf if settings are open
        if (settingsWindow != null && settingsWindow.activeSelf)
        {
            if (leafSelector != null) leafSelector.SetActive(false);
            return;
        }

        HandleHover();

        if (Input.GetMouseButtonDown(0))
        {
            DetectClick();
        }
    }

    void HandleHover()
    {
        if (leafSelector == null) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.name == "play_gamejam" ||
                hit.collider.name == "settings_gamejam" ||
                hit.collider.name == "exit_gamejam")
            {
                leafSelector.SetActive(true);

                // --- POSITION LOGIC ---
                float halfWidth = hit.collider.bounds.extents.x;
                float leftEdgeX = hit.transform.position.x - halfWidth;
                Vector3 newPos = new Vector3(leftEdgeX - padding, hit.transform.position.y, hit.transform.position.z);

                leafSelector.transform.position = newPos;

                // --- ROTATION LOGIC (UPDATED TO X) ---
                // Vector3.right = Rotate around X axis (Vertical flip effect)
                leafSelector.transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
            }
            else
            {
                leafSelector.SetActive(false);
            }
        }
        else
        {
            leafSelector.SetActive(false);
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
                SceneManager.LoadScene("Story_Prologue");
            }
            else if (hit.collider.name == "exit_gamejam")
            {
                Application.Quit();
            }
            else if (hit.collider.name == "settings_gamejam")
            {
                if (settingsWindow != null) settingsWindow.SetActive(true);
                if (menuContainer != null) menuContainer.SetActive(false);
            }
        }
    }

    public void CloseSettings()
    {
        if (settingsWindow != null) settingsWindow.SetActive(false);
        if (menuContainer != null) menuContainer.SetActive(true);
    }
}