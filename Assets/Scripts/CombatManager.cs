using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : NetworkBehaviour
{
    private const int HandSize = 5, MaxEnergy = 3;

    [SerializeField] private CardDatabase database;
    [SerializeField] private CardData[] starterDeck;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform hand;
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private Button endTurnButton;

    private class PlayerState
    {
        public List<int> Draw = new(), Hand = new(), Discard = new();
        public int Energy;
        public bool Ended;
    }

    private readonly Dictionary<ulong, PlayerState> players = new(); // host only

    private void Start() => endTurnButton.onClick.AddListener(() => EndTurnRpc());

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback += RemovePlayer;
        JoinRpc();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback -= RemovePlayer;
    }

    [Rpc(SendTo.Server)]
    private void JoinRpc(RpcParams rpc = default)
    {
        var player = new PlayerState { Draw = starterDeck.Select(database.GetId).ToList() };
        Shuffle(player.Draw);
        players[rpc.Receive.SenderClientId] = player;
        StartTurn(player);
        Send(rpc.Receive.SenderClientId);
    }

    [Rpc(SendTo.Server)]
    private void PlayCardRpc(int index, RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (!players.TryGetValue(id, out var player) || player.Ended)
            return;
        if (index < 0 || index >= player.Hand.Count)
            return;

        int cardId = player.Hand[index];
        int cost = database.GetCard(cardId).energyCost;
        if (cost > player.Energy)
            return;

        player.Energy -= cost;
        player.Hand.RemoveAt(index);
        player.Discard.Add(cardId); // card effects come next
        Send(id);
    }

    [Rpc(SendTo.Server)]
    private void EndTurnRpc(RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (!players.TryGetValue(id, out var player))
            return;
        player.Ended = true;
        Send(id);
        TryNextTurn();
    }

    private void RemovePlayer(ulong id)
    {
        players.Remove(id);
        TryNextTurn();
    }

    private void TryNextTurn()
    {
        if (players.Count == 0 || !players.Values.All(p => p.Ended))
            return;

        foreach (var pair in players)
        {
            StartTurn(pair.Value);
            Send(pair.Key);
        }
    }

    private void StartTurn(PlayerState player)
    {
        player.Discard.AddRange(player.Hand);
        player.Hand.Clear();
        player.Energy = MaxEnergy;
        player.Ended = false;

        while (player.Hand.Count < HandSize)
        {
            if (player.Draw.Count == 0)
            {
                if (player.Discard.Count == 0)
                    break;
                player.Draw.AddRange(player.Discard);
                player.Discard.Clear();
                Shuffle(player.Draw);
            }
            player.Hand.Add(player.Draw[^1]);
            player.Draw.RemoveAt(player.Draw.Count - 1);
        }
    }

    private static void Shuffle(List<int> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }

    private void Send(ulong id)
    {
        var player = players[id];
        ShowHandRpc(player.Hand.ToArray(), player.Energy, player.Ended, RpcTarget.Single(id, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void ShowHandRpc(int[] cards, int energy, bool ended, RpcParams rpc = default)
    {
        energyText.text = $"Energy {energy}/{MaxEnergy}";
        endTurnButton.interactable = !ended;

        foreach (Transform child in hand)
            Destroy(child.gameObject);

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            CardData card = database.GetCard(cards[i]);
            CardView view = Instantiate(cardPrefab, transform);
            ((RectTransform)view.transform).anchoredPosition = new Vector2((i - (cards.Length - 1) / 2f) * 200, 0);
            view.Show(card);

            var button = view.GetComponent<Button>();
            button.interactable = !ended && card.energyCost <= energy;
            button.onClick.AddListener(() => PlayCardRpc(index));
        }
    }
}
