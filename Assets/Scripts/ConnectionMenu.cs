using Unity.Netcode;
using UnityEngine;

public class ConnectionMenu : MonoBehaviour
{
    private const int MaxPlayers = 4;
    private NetworkManager network;

    private void Start()
    {
        network = NetworkManager.Singleton;
        network.NetworkConfig.ConnectionApproval = true;
        network.ConnectionApprovalCallback = ApproveConnection;
    }

    // Runs on the host whenever someone tries to join
    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        bool hasRoom = network.ConnectedClientsIds.Count < MaxPlayers;
        response.Approved = hasRoom;
        response.CreatePlayerObject = false;
        if (!hasRoom)
            response.Reason = "The game is full.";
    }

    // Temporary test UI, to be replaced later
    private void OnGUI()
    {
        GUI.matrix = Matrix4x4.Scale(new Vector3(2, 2, 1));

        if (!network.IsListening)
        {
            if (GUILayout.Button("Host"))
                network.StartHost();
            if (GUILayout.Button("Join"))
                network.StartClient();
            GUILayout.Label(network.DisconnectReason);
            return;
        }

        string status = network.IsHost || network.IsConnectedClient ? $"Players: {network.ConnectedClientsIds.Count}/{MaxPlayers}" : "Connecting...";
        GUILayout.Label(status);

        if (GUILayout.Button("Leave"))
            network.Shutdown();
    }
}
