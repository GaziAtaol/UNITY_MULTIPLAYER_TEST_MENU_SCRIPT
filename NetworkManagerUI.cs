using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;

/// <summary>
/// Network Manager UI - Host ve Client butonları
/// Bootstrap scene'de kullanılır
/// </summary>
public class NetworkManagerUI : MonoBehaviour
{
    [Header("UI Buttons")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button serverButton;
    
    [Header("UI Panel (Optional)")]
    [SerializeField] private GameObject menuPanel;
    
    private void Start()
    {
        // Buton listener'ları ekle
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClicked);
        
        if (clientButton != null)
            clientButton.onClick.AddListener(OnClientClicked);
        
        if (serverButton != null)
            serverButton.onClick.AddListener(OnServerClicked);
        
        // Cursor görünür yap
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        Debug.Log("[NetworkManagerUI] UI initialized");
    }
    
    private void OnHostClicked()
    {
        Debug.Log("[NetworkManagerUI] Starting Host...");
        
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartHost();
            HideMenu();
        }
        else
        {
            Debug.LogError("[NetworkManagerUI] NetworkManager.Singleton is null!");
        }
    }
    
    private void OnClientClicked()
    {
        Debug.Log("[NetworkManagerUI] Starting Client...");
        
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartClient();
            HideMenu();
        }
        else
        {
            Debug.LogError("[NetworkManagerUI] NetworkManager.Singleton is null!");
        }
    }
    
    private void OnServerClicked()
    {
        Debug.Log("[NetworkManagerUI] Starting Server...");
        
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartServer();
            HideMenu();
        }
        else
        {
            Debug.LogError("[NetworkManagerUI] NetworkManager.Singleton is null!");
        }
    }
    
    private void HideMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        
        // Cursor'u kilitle (oyun başladı)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
