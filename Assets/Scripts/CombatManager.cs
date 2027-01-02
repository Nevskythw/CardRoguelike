using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : NetworkBehaviour
{
    private const int HandSize = 5, MaxEnergy = 3, MaxHp = 50;

    [SerializeField] private CardDatabase database;
    [SerializeField] private CardData[] starterDeck;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform hand;
    [SerializeField] private TMP_Text energyText, floorText;
    [SerializeField] private Button endTurnButton, enemyButton;
    [SerializeField] private Button[] playerButtons;
    [SerializeField] private RectTransform enemyHpFill;
    [SerializeField] private RectTransform[] playerHpFills;
    [SerializeField] private EndPanel endPanel;
    private int turn = 1;

    private class PlayerState
    {
        public List<int> Draw = new(), Hand = new(), Discard = new();
        public int Energy, Block, Hp = MaxHp;
        public bool Ended;
        public int DamageDealt, HealingDone, DamageTaken, CardsPlayed;
    }

    // Host only
    private readonly Dictionary<ulong, PlayerState> players = new();
    private int enemyHp, enemyMaxHp, enemyDamage;
    private bool gameOver;

    // This player's screen
    private ulong[] showIds = new ulong[0];
    private int selected = -1;
    private CardData selectedCard;
    private Transform selectedView;

    private void Start()
    {
        endTurnButton.onClick.AddListener(() => EndTurnRpc());
        enemyButton.onClick.AddListener(() => ClickTarget(CardTarget.Enemy, 0));

        for (int i = 0; i < playerButtons.Length; i++)
        {
            int slot = i;
            playerButtons[i].onClick.AddListener(() =>
            {
                if (slot < showIds.Length)
                    ClickTarget(CardTarget.AnyPlayer, showIds[slot]);
            });
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            // Scale the enemy to the number of players
            int index = Mathf.Clamp(NetworkManager.ConnectedClientsIds.Count, 1, 4) - 1;
            float[] hpScale = { .7f, .85f, 1f, 1.2f };
            float[] damageScale = { .7f, .85f, 1f, 1.15f };
            enemyHp = enemyMaxHp = Mathf.RoundToInt(60 * hpScale[index]);
            enemyDamage = Mathf.RoundToInt(8 * damageScale[index]);
            NetworkManager.OnClientDisconnectCallback += RemovePlayer;
        }
        JoinRpc();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
            NetworkManager.OnClientDisconnectCallback -= RemovePlayer;
    }

    // ---------- Input ----------

    private void ClickCard(int index, CardData card, Transform view)
    {
        if (card.target != CardTarget.Enemy && card.target != CardTarget.AnyPlayer)
        {
            PlayCardRpc(index, 0);
            return;
        }

        if (selectedView)
            selectedView.localScale = Vector3.one;
        if (selected == index)
        {
            selected = -1;
            return;
        }

        selected = index;
        selectedCard = card;
        selectedView = view;
        view.localScale = Vector3.one * 1.15f;
    }

    private void ClickTarget(CardTarget kind, ulong targetId)
    {
        if (selected >= 0 && selectedCard.target == kind)
            PlayCardRpc(selected, targetId);
    }

    // ---------- Host rules ----------

    [Rpc(SendTo.Server)]
    private void JoinRpc(RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        var player = new PlayerState { Draw = starterDeck.Select(database.GetId).ToList() };
        Shuffle(player.Draw);
        players[id] = player;
        StartTurn(player);
        Send(id);
        Broadcast();
    }

    [Rpc(SendTo.Server)]
    private void PlayCardRpc(int index, ulong targetId, RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (gameOver || !players.TryGetValue(id, out var player))
            return;
        if (player.Ended || player.Hp <= 0)
            return;
        if (index < 0 || index >= player.Hand.Count)
            return;

        int cardId = player.Hand[index];
        CardData card = database.GetCard(cardId);
        if (card.energyCost > player.Energy)
            return;

        if (card.target == CardTarget.AnyPlayer && (!players.TryGetValue(targetId, out var ally) || ally.Hp <= 0))
            return;

        player.Energy -= card.energyCost;
        player.CardsPlayed++;
        player.Hand.RemoveAt(index);

        foreach (CardEffect effect in card.effects)
            Apply(effect, card, player, targetId);

        player.Discard.Add(cardId);

        if (enemyHp == 0)
            gameOver = true;
        Send(id);
        Broadcast();
    }

    private void Apply(CardEffect effect, CardData card, PlayerState caster, ulong targetId)
    {
        IEnumerable<PlayerState> receivers = new[] { caster };
        if (!effect.onCaster && card.target == CardTarget.AnyPlayer)
            receivers = new[] { players[targetId] };
        if (!effect.onCaster && card.target == CardTarget.AllPlayers)
            receivers = players.Values.Where(p => p.Hp > 0);

        switch (effect.type)
        {
            case EffectType.Damage:
                int dealt = Mathf.Min(effect.amount, enemyHp);
                enemyHp -= dealt;
                caster.DamageDealt += dealt;
                break;
            case EffectType.Block:
                foreach (var p in receivers)
                    p.Block += effect.amount;
                break;
            case EffectType.Heal:
                foreach (var p in receivers)
                {
                    int healed = Mathf.Min(effect.amount, MaxHp - p.Hp);
                    p.Hp += healed;
                    caster.HealingDone += healed;
                }
                break;
            case EffectType.Draw:
                DrawCards(caster, effect.amount);
                break;
            case EffectType.GainEnergy:
                caster.Energy += effect.amount;
                break;
        }
    }


    [Rpc(SendTo.Server)]
    private void EndTurnRpc(RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (gameOver || !players.TryGetValue(id, out var player))
            return;
        player.Ended = true;
        Send(id);
        TryNextTurn();
    }

    private void RemovePlayer(ulong id)
    {
        if (NetworkManager.ShutdownInProgress)
            return;
        players.Remove(id);
        TryNextTurn();
        Broadcast();
    }

    private void TryNextTurn()
    {
        var living = players.Values.Where(p => p.Hp > 0).ToList();
        if (gameOver || living.Count == 0 || !living.All(p => p.Ended))
            return;

        // Enemy turn: attack one random player
        PlayerState victim = living[Random.Range(0, living.Count)];
        int damage = Mathf.Max(0, enemyDamage - victim.Block);
        victim.DamageTaken += Mathf.Min(damage, victim.Hp);
        victim.Hp = Mathf.Max(0, victim.Hp - damage);
        if (victim.Hp == 0 && living.Count == 1)
            gameOver = true;
        if (!gameOver)
            turn++;

        gameOver = players.Values.All(p => p.Hp <= 0);

        foreach (var pair in players)
        {
            if (!gameOver)
                StartTurn(pair.Value);
            Send(pair.Key);
        }
        Broadcast();
    }

    private void StartTurn(PlayerState player)
    {
        player.Discard.AddRange(player.Hand);
        player.Hand.Clear();
        player.Energy = MaxEnergy;
        player.Block = 0;
        player.Ended = false;
        if (player.Hp > 0)
            DrawCards(player, HandSize);
    }

    private void DrawCards(PlayerState player, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (player.Draw.Count == 0)
            {
                if (player.Discard.Count == 0)
                    return;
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

    // ---------- Sending to screens ----------

    private void Send(ulong id)
    {
        var player = players[id];
        bool locked = player.Ended || player.Hp <= 0 || gameOver;
        ShowHandRpc(player.Hand.ToArray(), player.Energy, locked, RpcTarget.Single(id, RpcTargetUse.Temp));
    }

    private void Broadcast()
    {
        var ids = players.Keys.OrderBy(id => id).ToArray();
        ShowBoardRpc(ids, ids.Select(id => players[id].Hp).ToArray(), ids.Select(id => players[id].Block).ToArray(), enemyHp, enemyMaxHp, enemyDamage, gameOver);
        if (gameOver)
            ShowEndRpc(enemyHp == 0, turn, ids,
                ids.Select(id => players[id].DamageDealt).ToArray(),
                ids.Select(id => players[id].HealingDone).ToArray(),
                ids.Select(id => players[id].DamageTaken).ToArray(),
                ids.Select(id => players[id].CardsPlayed).ToArray());
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowEndRpc(bool won, int turns, ulong[] ids, int[] damage, int[] healing, int[] taken, int[] played)
    {
        var stats = ids.Select((id, i) =>
            $"Player {i + 1}{(id == NetworkManager.LocalClientId ? " (You)" : "")}\n\n" +
            $"Damage: {damage[i]}\nHealing: {healing[i]}\n" +
            $"Damage Taken: {taken[i]}\nCards Played: {played[i]}").ToArray();

        endPanel.Show(won ? "VICTORY!" : "DEFEAT", $"Floor 1 / 6   ·   Turns: {turns}", stats);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowBoardRpc(ulong[] ids, int[] hp, int[] block, int bossHp, int bossMaxHp, int bossDamage, bool over)
    {
        showIds = ids;

        for (int i = 0; i < playerButtons.Length; i++)
        {
            playerButtons[i].gameObject.SetActive(i < ids.Length);
            if (i >= ids.Length)
                continue;

            string you = ids[i] == NetworkManager.LocalClientId ? " (You)" : "";
            playerButtons[i].GetComponentInChildren<TMP_Text>().text = $"Player {i + 1}{you}\nHP {hp[i]}/{MaxHp}   Block {block[i]}";
            playerHpFills[i].anchorMax = new Vector2((float)hp[i] / MaxHp, 1);
        }

        enemyHpFill.anchorMax = new Vector2((float)bossHp / bossMaxHp, 1);
        enemyButton.GetComponentInChildren<TMP_Text>().text = $"Slime\nHP {bossHp}/{bossMaxHp}\nAttack {bossDamage}";

        if (over)
            floorText.text = bossHp == 0 ? "VICTORY!" : "DEFEAT";
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void ShowHandRpc(int[] cards, int energy, bool locked, RpcParams rpc = default)
    {
        selected = -1;
        energyText.text = $"Energy {energy}/{MaxEnergy}";
        endTurnButton.interactable = !locked;

        foreach (Transform child in hand)
            Destroy(child.gameObject);

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            CardData card = database.GetCard(cards[i]);
            CardView view = Instantiate(cardPrefab, hand);
            ((RectTransform)view.transform).anchoredPosition = new Vector2((i - (cards.Length - 1) / 2f) * 175, 0);
            view.Show(card);

            var button = view.GetComponent<Button>();
            button.interactable = !locked && card.energyCost <= energy;
            button.onClick.AddListener(() => ClickCard(index, card, view.transform));
        }
    }
}
