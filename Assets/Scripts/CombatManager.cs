using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : NetworkBehaviour
{
    private const int HandSize = 5, MaxEnergy = 3, PlayerMaxHp = 50;

    [SerializeField] private CardDatabase database;
    [SerializeField] private CardData[] starterDeck;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform hand;
    [SerializeField] private TMP_Text energyText, floorText;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private Button[] playerButtons, enemyButtons;
    [SerializeField] private RectTransform[] playerHpFills, enemyHpFills;
    [SerializeField] private EnemyData[] enemyTypes;
    [SerializeField] private EndPanel endPanel;

    private class PlayerState : Fighter
    {
        public List<int> Draw = new(), Hand = new(), Discard = new();
        public int Energy, DamageDealt, HealingDone, DamageTaken, CardsPlayed;
        public bool Ended;
    }

    private class Enemy : Fighter
    {
        public int Type, Damage;
    }

    // Host only
    private readonly Dictionary<ulong, PlayerState> players = new();
    private readonly List<Enemy> enemies = new();
    private int turn = 1;
    private bool gameOver;

    // This player's screen
    private ulong[] showIds = new ulong[0];
    private int selected = -1;
    private CardData selectedCard;
    private Transform selectedView;

    private void Start()
    {
        endTurnButton.onClick.AddListener(() => EndTurnRpc());

        for (int i = 0; i < enemyButtons.Length; i++)
        {
            int slot = i;
            enemyButtons[i].onClick.AddListener(() =>
                ClickTarget(CardTarget.Enemy, (ulong)slot));
        }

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
            SpawnEnemies();
            NetworkManager.OnClientDisconnectCallback += RemovePlayer;
        }
        JoinRpc();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer) NetworkManager.OnClientDisconnectCallback -= RemovePlayer;
    }

    private void SpawnEnemies()
    {
        int index = Mathf.Clamp(NetworkManager.ConnectedClientsIds.Count, 1, 4) - 1;
        float[] hpScale = { .7f, .85f, 1f, 1.2f };
        float[] damageScale = { .7f, .85f, 1f, 1.15f };
        int count = Random.Range(2, 4); // 2 or 3

        for (int i = 0; i < count; i++)
        {
            int type = Random.Range(0, enemyTypes.Length);
            int hp = Mathf.RoundToInt(enemyTypes[type].maxHp * hpScale[index]);
            enemies.Add(new Enemy
            {
                Type = type,
                Hp = hp,
                MaxHp = hp,
                Damage = Mathf.RoundToInt(enemyTypes[type].damage * damageScale[index])
            });
        }
    }

    // ---------- Input ----------

    private void ClickCard(int index, CardData card, Transform view)
    {
        if (card.target != CardTarget.Enemy && card.target != CardTarget.AnyPlayer)
        {
            PlayCardRpc(index, 0);
            return;
        }

        if (selectedView) selectedView.localScale = Vector3.one;
        if (selected == index) { selected = -1; return; }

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
        var player = new PlayerState
        {
            Hp = PlayerMaxHp,
            MaxHp = PlayerMaxHp,
            Draw = starterDeck.Select(database.GetId).ToList()
        };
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
        if (gameOver || !players.TryGetValue(id, out var player)) return;
        if (player.Ended || player.Hp <= 0) return;
        if (index < 0 || index >= player.Hand.Count) return;

        int cardId = player.Hand[index];
        CardData card = database.GetCard(cardId);
        if (card.energyCost > player.Energy) return;

        if (card.target == CardTarget.AnyPlayer &&
            (!players.TryGetValue(targetId, out var ally) || ally.Hp <= 0)) return;
        if (card.target == CardTarget.Enemy &&
            (targetId >= (ulong)enemies.Count || enemies[(int)targetId].Hp <= 0)) return;

        player.Energy -= card.energyCost;
        player.CardsPlayed++;
        player.Hand.RemoveAt(index);

        foreach (CardEffect effect in card.effects)
            Apply(effect, card, player, targetId);

        player.Discard.Add(cardId);
        if (card.type == CardType.Attack) player.DamageTaken += player.Bleed();

        CheckGameOver();
        Send(id);
        Broadcast();
    }

    private void Apply(CardEffect effect, CardData card, PlayerState caster, ulong targetId)
    {
        IEnumerable<Fighter> friends = new Fighter[] { caster };
        if (!effect.onCaster && card.target == CardTarget.AnyPlayer)
            friends = new Fighter[] { players[targetId] };
        if (!effect.onCaster && card.target == CardTarget.AllPlayers)
            friends = players.Values.Where(p => p.Hp > 0);

        var foes = new List<Enemy>();
        if (card.target == CardTarget.Enemy) foes.Add(enemies[(int)targetId]);
        if (card.target == CardTarget.AllEnemies) foes.AddRange(enemies);
        foes.RemoveAll(e => e.Hp <= 0);

        switch (effect.type)
        {
            case EffectType.Damage:
                foreach (var e in foes)
                    caster.DamageDealt += e.Hit(effect.amount, card.element, caster);
                break;
            case EffectType.Block:
                foreach (var f in friends)
                    if (!f.Has(StatusType.Rooted)) f.Block += effect.amount;
                break;
            case EffectType.Heal:
                foreach (var f in friends)
                {
                    int healed = Mathf.Min(effect.amount, f.MaxHp - f.Hp);
                    f.Hp += healed;
                    caster.HealingDone += healed;
                }
                break;
            case EffectType.ApplyStatus:
                bool hitsEnemy = !effect.onCaster &&
                    (card.target == CardTarget.Enemy || card.target == CardTarget.AllEnemies);
                if (hitsEnemy)
                    foreach (var e in foes) e.AddStatus(effect.status, effect.amount);
                else
                    foreach (var f in friends) f.AddStatus(effect.status, effect.amount);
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
        if (gameOver || !players.TryGetValue(id, out var player) || player.Ended) return;
        player.Ended = true;
        Send(id);
        Broadcast();
        TryNextTurn();
    }

    private void RemovePlayer(ulong id)
    {
        if (NetworkManager.ShutdownInProgress) return;
        players.Remove(id);
        Broadcast();
        TryNextTurn();
    }

    private void TryNextTurn()
    {
        var living = players.Values.Where(p => p.Hp > 0).ToList();
        if (gameOver || living.Count == 0 || !living.All(p => p.Ended)) return;

        foreach (var p in living) p.Fade();
        foreach (var e in enemies) EnemyAct(e);

        if (enemies.Any(e => e.Hp > 0))
        {
            turn++;
            foreach (var p in players.Values) StartTurn(p);
        }

        CheckGameOver();
        foreach (ulong id in players.Keys) Send(id);
        Broadcast();
    }

    private void EnemyAct(Enemy enemy)
    {
        if (enemy.Hp <= 0) return;
        enemy.TickDamage();
        if (enemy.Hp <= 0) return;

        var targets = players.Values.Where(p => p.Hp > 0).ToList();
        if (targets.Count == 0) return;

        PlayerState victim = targets[Random.Range(0, targets.Count)];
        victim.DamageTaken += victim.Hit(enemy.Damage, Element.Neutral, enemy);

        EnemyData data = enemyTypes[enemy.Type];
        if (data.statusOnHit != StatusType.None)
            victim.AddStatus(data.statusOnHit, data.statusAmount);

        enemy.Bleed();
        enemy.Fade();
    }

    private void CheckGameOver() =>
        gameOver = enemies.All(e => e.Hp <= 0) || players.Values.All(p => p.Hp <= 0);

    private void StartTurn(PlayerState player)
    {
        player.Discard.AddRange(player.Hand);
        player.Hand.Clear();
        player.Energy = MaxEnergy;
        player.Block = 0;
        player.Ended = false;
        if (player.Hp <= 0) return;

        player.DamageTaken += player.TickDamage();
        if (player.Hp > 0) DrawCards(player, HandSize);
    }

    private void DrawCards(PlayerState player, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (player.Draw.Count == 0)
            {
                if (player.Discard.Count == 0) return;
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
        ShowHandRpc(player.Hand.ToArray(), player.Energy, locked,
            RpcTarget.Single(id, RpcTargetUse.Temp));
    }

    private void Broadcast()
    {
        var ids = players.Keys.OrderBy(id => id).ToArray();

        ShowBoardRpc(ids,
            ids.Select(id => players[id].Hp).ToArray(),
            ids.Select(id => players[id].Block).ToArray(),
            ids.Select(id => players[id].Ended).ToArray(),
            ids.SelectMany(id => players[id].Status).ToArray());

        ShowEnemiesRpc(
            enemies.Select(e => e.Type).ToArray(),
            enemies.Select(e => e.Hp).ToArray(),
            enemies.Select(e => e.MaxHp).ToArray(),
            enemies.Select(e => e.Damage).ToArray(),
            enemies.SelectMany(e => e.Status).ToArray());

        if (gameOver)
            ShowEndRpc(enemies.All(e => e.Hp <= 0), turn, ids,
                ids.Select(id => players[id].DamageDealt).ToArray(),
                ids.Select(id => players[id].HealingDone).ToArray(),
                ids.Select(id => players[id].DamageTaken).ToArray(),
                ids.Select(id => players[id].CardsPlayed).ToArray());
    }

    private static string StatusText(int[] all, int start) =>
        string.Join("  ", Enumerable.Range(0, Fighter.StatusCount)
            .Where(s => all[start + s] > 0)
            .Select(s => $"{(StatusType)s} {all[start + s]}"));

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowBoardRpc(ulong[] ids, int[] hp, int[] block, bool[] ready, int[] statuses)
    {
        showIds = ids;

        for (int i = 0; i < playerButtons.Length; i++)
        {
            playerButtons[i].gameObject.SetActive(i < ids.Length);
            if (i >= ids.Length) continue;

            string you = ids[i] == NetworkManager.LocalClientId ? " (You)" : "";
            string mark = ready[i] ? " <color=#7CFC7C>READY</color>" : "";
            playerButtons[i].GetComponentInChildren<TMP_Text>().text =
                $"Player {i + 1}{you}{mark}\nHP {hp[i]}/{PlayerMaxHp}   Block {block[i]}\n" +
                StatusText(statuses, i * Fighter.StatusCount);
            playerHpFills[i].anchorMax = new Vector2((float)hp[i] / PlayerMaxHp, 1);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowEnemiesRpc(int[] types, int[] hp, int[] maxHp, int[] damage, int[] statuses)
    {
        for (int i = 0; i < enemyButtons.Length; i++)
        {
            bool alive = i < types.Length && hp[i] > 0;
            enemyButtons[i].gameObject.SetActive(alive);
            if (!alive) continue;

            enemyButtons[i].GetComponentInChildren<TMP_Text>().text =
                $"{enemyTypes[types[i]].enemyName}\nHP {hp[i]}/{maxHp[i]}\nAttack {damage[i]}\n" +
                StatusText(statuses, i * Fighter.StatusCount);
            enemyHpFills[i].anchorMax = new Vector2((float)hp[i] / maxHp[i], 1);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ShowEndRpc(bool won, int turns, ulong[] ids,
        int[] damage, int[] healing, int[] taken, int[] played)
    {
        var stats = ids.Select((id, i) =>
            $"Player {i + 1}{(id == NetworkManager.LocalClientId ? " (You)" : "")}\n\n" +
            $"Damage: {damage[i]}\nHealing: {healing[i]}\n" +
            $"Damage taken: {taken[i]}\nCards played: {played[i]}").ToArray();

        floorText.text = won ? "VICTORY!" : "DEFEAT";
        endPanel.Show(floorText.text, $"Floor 1 / 6   ·   Turns: {turns}", stats);
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void ShowHandRpc(int[] cards, int energy, bool locked, RpcParams rpc = default)
    {
        selected = -1;
        energyText.text = $"Energy {energy}/{MaxEnergy}";
        endTurnButton.interactable = !locked;

        foreach (Transform child in hand) Destroy(child.gameObject);

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            CardData card = database.GetCard(cards[i]);
            CardView view = Instantiate(cardPrefab, hand);
            ((RectTransform)view.transform).anchoredPosition =
                new Vector2((i - (cards.Length - 1) / 2f) * 175, 0);
            view.Show(card);

            var button = view.GetComponent<Button>();
            button.interactable = !locked && card.energyCost <= energy;
            button.onClick.AddListener(() => ClickCard(index, card, view.transform));
        }
    }
}
