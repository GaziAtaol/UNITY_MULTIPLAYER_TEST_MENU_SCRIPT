using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main Menu Manager - Play butonuna basınca oyuna geçiş
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button playButton;
    
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Bootstrap";
    
    private void Start()
    {
        // Play butonuna listener ekle
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
            Debug.Log("[MainMenu] Play button listener eklendi");
        }
        else
        {
            Debug.LogError("[MainMenu] Play button atanmadı!");
        }
        
        // Cursor'u görünür yap
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    private void OnPlayButtonClicked()
    {
        Debug.Log($"[MainMenu] Play butonuna tıklandı. {gameSceneName} scene'i yükleniyor...");
        
        // Bootstrap scene'i yükle
        SceneManager.LoadScene(gameSceneName);
    }
    
    // Opsiyonel: Quit butonu için
    public void OnQuitButtonClicked()
    {
        Debug.Log("[MainMenu] Quit butonuna tıklandı. Uygulama kapanıyor...");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
