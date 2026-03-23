using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;

/// <summary>
/// Network Manager UI - Handles Host, Client, Server, and Disconnect button interactions.
/// Used in the Bootstrap scene to let the player choose their network role.
/// Assign UI references via the Inspector and optionally provide a status Text element
/// to display live connection feedback.
/// </summary>
public class NetworkManagerUI : MonoBehaviour
{
    [Header("UI Buttons")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button serverButton;
    [SerializeField] private Button disconnectButton;

    [Header("UI Panel (Optional)")]
    [SerializeField] private GameObject menuPanel;

    [Header("Status (Optional)")]
    [SerializeField] private Text statusText;

    private void Start()
    {
        // Wire up role buttons
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClicked);

        if (clientButton != null)
            clientButton.onClick.AddListener(OnClientClicked);

        if (serverButton != null)
            serverButton.onClick.AddListener(OnServerClicked);

        // Wire up disconnect button and hide it initially
        if (disconnectButton != null)
        {
            disconnectButton.onClick.AddListener(OnDisconnectClicked);
            disconnectButton.gameObject.SetActive(false);
        }

        // Ensure cursor is visible and unlocked in the Bootstrap menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetStatus("Choose a network role to begin.");
        Debug.Log("[NetworkManagerUI] UI initialized.");
    }

    private void OnEnable()
    {
        // Subscribe to network lifecycle events when this component is active
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted += OnServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks or stale callbacks
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    // -------------------------------------------------------------------------
    // Button handlers
    // -------------------------------------------------------------------------

    private void OnHostClicked()
    {
        if (!EnsureNetworkManager()) return;

        Debug.Log("[NetworkManagerUI] Starting Host...");
        SetStatus("Starting host...");
        NetworkManager.Singleton.StartHost();
        ShowDisconnectButton(true);
        HideMenu();
    }

    private void OnClientClicked()
    {
        if (!EnsureNetworkManager()) return;

        Debug.Log("[NetworkManagerUI] Starting Client...");
        SetStatus("Connecting to server...");
        NetworkManager.Singleton.StartClient();
        ShowDisconnectButton(true);
        HideMenu();
    }

    private void OnServerClicked()
    {
        if (!EnsureNetworkManager()) return;

        Debug.Log("[NetworkManagerUI] Starting Server...");
        SetStatus("Starting server...");
        NetworkManager.Singleton.StartServer();
        ShowDisconnectButton(true);
        HideMenu();
    }

    private void OnDisconnectClicked()
    {
        if (!EnsureNetworkManager()) return;

        Debug.Log("[NetworkManagerUI] Disconnecting...");
        NetworkManager.Singleton.Shutdown();
        ShowDisconnectButton(false);
        ShowMenu();
        SetStatus("Disconnected. Choose a network role to begin.");

        // Restore cursor for menu navigation
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // -------------------------------------------------------------------------
    // Network event callbacks
    // -------------------------------------------------------------------------

    private void OnServerStarted()
    {
        Debug.Log("[NetworkManagerUI] Server started.");
        SetStatus("Server started. Waiting for clients...");
    }

    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            Debug.Log($"[NetworkManagerUI] Local client connected (ID: {clientId}).");
            SetStatus($"Connected as client (ID: {clientId}).");
        }
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            Debug.Log($"[NetworkManagerUI] Local client disconnected (ID: {clientId}).");
            SetStatus("Disconnected from server.");
            ShowDisconnectButton(false);
            ShowMenu();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private bool EnsureNetworkManager()
    {
        if (NetworkManager.Singleton != null) return true;

        Debug.LogError("[NetworkManagerUI] NetworkManager.Singleton is null!");
        SetStatus("Error: NetworkManager not found in scene.");
        return false;
    }

    private void HideMenu()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        // Lock cursor once gameplay begins
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ShowMenu()
    {
        if (menuPanel != null)
            menuPanel.SetActive(true);
    }

    private void ShowDisconnectButton(bool show)
    {
        if (disconnectButton != null)
            disconnectButton.gameObject.SetActive(show);
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
