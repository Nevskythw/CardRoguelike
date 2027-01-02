using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private const int MaxPlayers = 4;
    private static ISession session; // survives scene changes

    [SerializeField] private GameObject menuPanel, lobbyPanel;
    [SerializeField] private Button hostButton, joinButton, quitButton, leaveButton;
    [SerializeField] private TMP_Text statusText, codeText;
    [SerializeField] private TMP_InputField codeInput;

    private NetworkManager network;
    private bool busy, wasOnline, leftByChoice;
    private string message = "";

    private void Start()
    {
        network = NetworkManager.Singleton;
        network.NetworkConfig.ConnectionApproval = true;
        network.ConnectionApprovalCallback = ApproveConnection;

        hostButton.onClick.AddListener(Host);
        joinButton.onClick.AddListener(Join);
        leaveButton.onClick.AddListener(Leave);
        quitButton.onClick.AddListener(Application.Quit);
    }

    private void Host() => Connect(async () =>
    {
        var options = new SessionOptions { MaxPlayers = MaxPlayers }.WithRelayNetwork();
        session = await MultiplayerService.Instance.CreateSessionAsync(options);
    });

    private void Join() => Connect(async () =>
    {
        string code = codeInput.text.Trim().ToUpper();
        session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);
    });

    private async void Connect(Func<Task> action)
    {
        if (busy)
            return;
        busy = true;
        message = "Connecting...";

        try
        {
            await SignIn();
            await action();
            message = "";
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            message = "Could not connect. Check the code and your internet.";
        }

        busy = false;
    }

    private static async Task SignIn()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            // A random profile lets several test windows sign in separately
            var options = new InitializationOptions();
            options.SetProfile("p" + Guid.NewGuid().ToString("N").Substring(0, 8));
            await UnityServices.InitializeAsync(options);
        }

        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    public static async Task LeaveSession()
    {
        if (session == null)
            return;
        ISession old = session;
        session = null;

        try
        {
            await old.LeaveAsync();
        }
        catch (Exception e)
        {
            Debug.LogWarning(e.Message);
        }
    }

    private async void Leave()
    {
        leftByChoice = true;
        await LeaveSession();
        if (network.IsListening)
            network.Shutdown();
    }

    private async void Update()
    {
        bool online = network.IsListening;
        menuPanel.SetActive(!online);
        lobbyPanel.SetActive(online);
        hostButton.interactable = joinButton.interactable = !busy;
        codeText.text = session != null ? $"Room code: {session.Code}" : "";

        if (online)
        {
            wasOnline = true;
            statusText.text = network.IsHost || network.IsConnectedClient ? $"Players: {network.ConnectedClientsIds.Count}/{MaxPlayers}" : "Connecting...";
            return;
        }

        statusText.text = message;

        // Runs once, right after we go offline
        if (wasOnline)
        {
            wasOnline = false;
            message = leftByChoice ? "" : "Connection lost.";
            leftByChoice = false;
            await LeaveSession();
        }
    }

    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        response.Approved = network.ConnectedClientsIds.Count < MaxPlayers && SceneManager.GetActiveScene().name == "MainMenu";
        response.CreatePlayerObject = false;
    }
}
