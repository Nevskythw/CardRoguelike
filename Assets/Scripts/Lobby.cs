using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Lobby : NetworkBehaviour
{
    [SerializeField] private TMP_Text[] slotTexts;
    [SerializeField] private Button readyButton, startButton;

    private readonly NetworkList<ulong> readyPlayers = new();

    private void Start()
    {
        readyButton.onClick.AddListener(() => ToggleReadyRpc());
        startButton.onClick.AddListener(StartGame);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;
        readyPlayers.Clear();
        NetworkManager.OnClientDisconnectCallback += RemovePlayer;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback -= RemovePlayer;
    }

    private void RemovePlayer(ulong id) => readyPlayers.Remove(id);

    [Rpc(SendTo.Server)]
    private void ToggleReadyRpc(RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (readyPlayers.Contains(id))
            readyPlayers.Remove(id);
        else
            readyPlayers.Add(id);
    }

    private bool EveryoneReady() => NetworkManager.ConnectedClientsIds.All(id => readyPlayers.Contains(id));

    private void StartGame()
    {
        if (IsServer && EveryoneReady())
            NetworkManager.SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }

    private void Update()
    {
        if (!IsSpawned)
            return;

        var players = NetworkManager.ConnectedClientsIds.OrderBy(id => id).ToList();

        for (int i = 0; i < slotTexts.Length; i++)
        {
            if (i >= players.Count)
            {
                slotTexts[i].text = "Empty";
                continue;
            }

            ulong id = players[i];
            string name = $"Player {i + 1}";
            if (id == NetworkManager.ServerClientId)
                name += " (Host)";
            if (id == NetworkManager.LocalClientId)
                name += "\n(You)";
            slotTexts[i].text = name + (readyPlayers.Contains(id) ? "\nREADY" : "\nNot ready");
        }

        startButton.gameObject.SetActive(IsHost);
        startButton.interactable = IsHost && EveryoneReady();
    }
}
