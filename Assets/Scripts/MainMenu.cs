using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private const int MaxPlayers = 4;

    [SerializeField] private GameObject menuPanel, lobbyPanel;
    [SerializeField] private Button hostButton, joinButton, quitButton, leaveButton;
    [SerializeField] private TMP_Text statusText;

    private NetworkManager network;

    private bool wasOnline, leftByChoice;
    private string offlineMessage = "";

    private void Start()
    {
        network = NetworkManager.Singleton;
        network.NetworkConfig.ConnectionApproval = true;
        network.ConnectionApprovalCallback = ApproveConnection;

        hostButton.onClick.AddListener(() => network.StartHost());
        joinButton.onClick.AddListener(() => network.StartClient());
        leaveButton.onClick.AddListener(() =>
        {
            leftByChoice = true;
            network.Shutdown();
        });
        quitButton.onClick.AddListener(Application.Quit);
    }

    private void Update()
    {
        bool online = network.IsListening;
        menuPanel.SetActive(!online);
        lobbyPanel.SetActive(online);

        if (online)
        {
            wasOnline = true;
            statusText.text = network.IsHost || network.IsConnectedClient ? $"Players: {network.ConnectedClientsIds.Count}/{MaxPlayers}" : "Connecting...";
            return;
        }

        // Runs once, right after we go offline
        if (wasOnline)
        {
            if (leftByChoice)
                offlineMessage = "";
            else if (network.DisconnectReason.Contains("The game is full"))
                offlineMessage = "The game is full.";
            else
                offlineMessage = "Could not connect or connection lost.";

            wasOnline = false;
            leftByChoice = false;
        }

        statusText.text = offlineMessage;
    }

    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        response.Approved = network.ConnectedClientsIds.Count < MaxPlayers && SceneManager.GetActiveScene().name == "MainMenu";
        response.CreatePlayerObject = false;
        if (!response.Approved)
            response.Reason = "The game is full.";
    }
}
