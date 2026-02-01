using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Needed for UI
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Settings")]
    public string sceneToLoad = "Forest";  // The name of the scene to go to
    public float waitDuration = 3.0f;      // How long to wait before fading starts
    public float fadeDuration = 1.0f;      // How long the fade takes

    [Header("UI Reference")]
    public CanvasGroup fadePanelGroup;     // Drag your Black Panel here

    void Start()
    {
        // Ensure the black panel is invisible when the scene starts
        if (fadePanelGroup != null)
        {
            fadePanelGroup.alpha = 0;
        }

        // Start the timer
        StartCoroutine(WaitAndLoad());
    }

    IEnumerator WaitAndLoad()
    {
        // 1. WAIT
        yield return new WaitForSeconds(waitDuration);

        // 2. FADE TO BLACK
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            // Math: Smoothly go from 0 (Clear) to 1 (Black)
            fadePanelGroup.alpha = timer / fadeDuration;
            yield return null; // Wait for next frame
        }

        // Ensure it's fully black at the end
        fadePanelGroup.alpha = 1;

        // 3. LOAD SCENE
        SceneManager.LoadScene(sceneToLoad);
    }
}