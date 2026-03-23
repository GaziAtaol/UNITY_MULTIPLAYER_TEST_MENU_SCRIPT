using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main Menu Manager - Handles Play and Quit button interactions on the main menu screen.
/// Attach this component to a GameObject in your MainMenu scene and assign the UI button
/// references via the Inspector.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Bootstrap";

    private void Start()
    {
        // Wire up Play button
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
            Debug.Log("[MainMenu] Play button listener added.");
        }
        else
        {
            Debug.LogError("[MainMenu] Play button is not assigned in the Inspector!");
        }

        // Wire up Quit button (optional)
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitButtonClicked);
            Debug.Log("[MainMenu] Quit button listener added.");
        }

        // Ensure cursor is visible and unlocked on the main menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnPlayButtonClicked()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("[MainMenu] Game scene name is not set!");
            return;
        }

        Debug.Log($"[MainMenu] Play button clicked. Loading scene: {gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnQuitButtonClicked()
    {
        Debug.Log("[MainMenu] Quit button clicked. Closing application...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
