# Elemental Run – Full Game Design Document

**Genre:** Multiplayer Roguelike Deckbuilder  
**Players:** 1–4  
**Session Length:** 45–60 minutes  
**Modes:** Co-op & Competitive  

---

## 1. Core Fantasy

You and up to three friends descend into a shifting elemental dungeon.  
Each player builds their own deck by opening packs, fighting elemental enemies, and making hard choices.  
Elements matter. Statuses matter. Synergies matter. Death is permanent (almost).

---

## 2. Game Modes

### Co-op
- Shared goal: Defeat the Final Boss together.
- Players can freely target each other with healing, defense, and buffs.
- Optional shared Team Relic.
- If a player dies, the group can continue.

### Competitive
- Highest score at the end of the run wins.
- Scoring: Damage dealt + Cards collected + Gold earned + Floors survived + Bosses killed.
- Players *can* target other players with attack cards.
- More aggressive events and steal options appear.

Players choose the mode in the Lobby before starting the run.

---

## 3. Lobby & Invitation System

### Lobby Screen

```
┌─────────────────────────────────────────────────────────────────────┐
│                         ELEMENTAL RUN – LOBBY                       │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Host: PlayerOne                                    Room Code: 7K2P │
│                                                                     │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐ │
│  │  PlayerOne  │  │  PlayerTwo  │  │   Empty     │  │   Empty     │ │
│  │   (Host)    │  │   Ready ✓   │  │  + Invite   │  │  + Invite   │ │
│  │   Ready ✓   │  │             │  │             │  │             │ │
│  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘ │
│                                                                     │
│  Mode:  ( ) Co-op    (•) Competitive                                │
│                                                                     │
│  Difficulty:  Normal  ▼                                             │
│                                                                     │
│  [ Invite Friends ]          [ Copy Room Code ]                     │
│                                                                     │
│  [ Start Run ]  (only Host can press, requires all ready)           │
│                                                                     │
│  [ Leave Lobby ]                                                    │
└─────────────────────────────────────────────────────────────────────┘
```

### Invitation Methods

**1. Room Code (Primary – easiest)**
- Host creates a lobby → gets a 4-character code (e.g. `7K2P`)
- Friends type the code in “Join with Code”
- Works across platforms, no friend list required

**2. Direct Invite**
- “Invite Friends” button opens a list of:
  - Platform friends (Steam, Discord, Xbox, PlayStation, etc.)
  - Recent players
- Sends a joinable invite link / notification

**3. Invite Link**
- Host can copy a full link (`elementalrun.game/join/7K2P`)
- Can be pasted in Discord, WhatsApp, etc.

**4. Cross-play**
- Room codes and links work across all platforms
- Platform friends list is optional convenience

### Lobby Rules
- Host controls Mode and base Difficulty
- Every player must press **Ready** before the Host can start
- Players can change their character / cosmetic while in lobby
- If the Host leaves, host status is transferred to the next player
- Maximum 4 players
- **Enemy difficulty automatically scales with the number of players** (see Section 3.1)

### Join Flow (for a friend)
1. Open game → Main Menu
2. Click **Join Run**
3. Enter Room Code **or** accept invite
4. Appear in the lobby
5. Press Ready

### 3.1 Player Count Difficulty Scaling

The game automatically adjusts enemy strength based on how many players are in the lobby.  
A run with 2 players should feel easier than a run with 4 players.

| Players | Enemy HP          | Enemy Damage      | Extra Effects                          |
|---------|-------------------|-------------------|----------------------------------------|
| 1       | 70%               | 70%               | Slightly fewer elites                  |
| 2       | 85%               | 85%               | Normal elite frequency                 |
| 3       | 100% (baseline)   | 100%              | Normal                                 |
| 4       | 120%              | 115%              | More elites + occasional extra enemy   |

**Additional scaling rules:**
- Bosses scale more aggressively than normal enemies.
- Status effect durations and intensities also scale slightly upward with more players.
- Gold and card reward quantities stay roughly the same (so more players still feel rewarding, just harder).
- In Co-op the scaling is applied normally.
- In Competitive the scaling is still applied (more players = harder shared enemies).

The Host can still choose a base Difficulty (Easy / Normal / Hard) on top of the automatic player-count scaling.

---

## 4. Run Structure (6 Floors)

| Floor | Content                          | Purpose                  |
|-------|----------------------------------|--------------------------|
| 1     | Easy battles + first pack        | Warm-up & first power    |
| 2     | Normal battles + Event           | Choices begin            |
| 3     | Elite + Shop                     | First major power spike  |
| 4     | Normal + Rest Site               | Recovery & upgrades      |
| 5     | Elite + Event                    | High risk / high reward  |
| 6     | Final Boss                       | Climax                   |

Map is a simple branching node map. Players choose paths individually or vote as a group.

---

## 5. Turn Structure (Simultaneous)

1. All living players take their turns **at the same time**.
2. Once every living player has finished, the **Enemy Turn** begins.
3. After the enemy turn → next round.

A “Ready” checkmark appears next to each player panel when they end their turn. Enemy turn only starts when all living players are ready.

---

## 6. Combat Rules

### Resources
- **Energy**: Starts at 3 per turn (can be increased by relics and card upgrades).
- **Hand Size**: 5 cards.
- Draw up to 5 cards at the start of every turn.

### Targeting
- Every card lets you **choose** the target.
- Attack / Status cards → Enemies (or other players in Competitive).
- Healing / Defense / Buff cards → Yourself or any other player.

### Death
- Reaching 0 HP = **permanent death** for the rest of the run.
- Rare **Revive** cards and relics exist (very hard to get).
- In Co-op the remaining players can continue.

---

## 7. Economy

### Gold
Earned from battles, elites, events, and selling cards.

**Gold is used for:**
- Buying Packs
- Buying Relics
- Removing a card from your deck
- Upgrading a card
- Extra healing at Rest sites
- Special event options

### Packs
- **Normal Pack**: 3 cards → keep 1
- **Rare Pack** (Elites & Bosses): Higher chance of Tier 3–4 and strong elemental cards

---

## 8. Card Anatomy

Every card has:

- **Name**
- **Energy Cost**
- **Tier** (I – IV)
- **Element** (Fire, Water, Plant, Thunder, Void, Earth, Neutral, etc.)
- **Type** (Attack, Defense, Heal, Status, Skill, etc.)
- **Short Description**
- **Item Icon** (the central graphic)

---

## 9. Element System

### Main Elements
- Fire
- Water
- Plant
- Thunder
- Void
- Earth
- Neutral

### Synergies
- Play **2 cards** of the same element in one turn → minor bonus
- Play **3+ cards** of the same element in one turn → major bonus or special effect

### Counters

| Attacking Element | Strong Against     | Weak Against       |
|-------------------|--------------------|--------------------|
| Fire              | Plant              | Water              |
| Water             | Fire, Earth        | Thunder, Plant     |
| Plant             | Water, Earth       | Fire               |
| Thunder           | Water              | Earth              |
| Earth             | Thunder            | Plant, Water       |
| Void              | All (slight bonus) | All (slight penalty) |

Hitting a counter deals **+50% damage** and/or applies a stronger status.

---

## 10. Status Effects

| Status        | Effect                                              | Common Sources      |
|---------------|-----------------------------------------------------|---------------------|
| Burn          | Takes damage at the start of its turn               | Fire                |
| Poison        | Takes damage at the start of its turn (stacks)      | Plant, Void, Poison |
| Wet           | Next Thunder attack against this target deals bonus damage | Water          |
| Rooted        | Cannot gain Block this turn                         | Plant, Earth        |
| Shocked       | Takes extra damage from the next attack             | Thunder             |
| Weak          | Deals less damage                                   | Various             |
| Vulnerable    | Takes more damage                                   | Various             |
| Shielded      | Gains temporary extra Block                         | Defense cards       |
| Bleeding      | Takes damage when it attacks                        | Bleeding cards      |
| Cursed        | Random negative effect at start of turn             | Void, Demon         |

### Status Interactions
- **Burn + Wet** → Wet removed, Burn intensified (steam explosion)
- **Poison + Burn** → Both tick, Poison spreads faster
- **Shocked + Wet** → Shocked becomes much stronger
- **Bleeding + Vulnerable** → Bleeding deals double damage
- **Void statuses** ignore most resistances but can backfire

### Elemental Synergy Bonuses
| # of Same Element | Bonus                                      |
|-------------------|--------------------------------------------|
| 2                 | +2 damage or +1 Block on those cards       |
| 3                 | Draw 1 card **or** gain 1 Energy           |
| 4+                | Powerful unique effect                     |

---

## 11. Example Cards

*(Inspired by assets in CardAssets.zip: Attack, Defense, Fire, Water, Plant, Thunder, Void, Poison, Heal, Bleeding, Demon, Slime, Soul, Earth, etc.)*

### Starter / Common
- **Ember Slash** (1 Energy, Fire, Attack) – Deal 6 damage. Apply 1 Burn.
- **Tidal Guard** (1, Water, Defense) – Gain 5 Block. Apply Wet to yourself.
- **Vine Whip** (1, Plant, Attack) – Deal 5 damage. Apply 1 Rooted.
- **Spark Bolt** (1, Thunder, Attack) – Deal 4 damage. Apply 1 Shocked.
- **Shadow Poke** (1, Void, Attack) – Deal 5 damage. Ignore Block.
- **Simple Mend** (1, Neutral, Heal) – Heal target for 6 HP.
- **Wooden Shield** (1, Earth, Defense) – Gain 7 Block.

### Stronger
- **Blazing Combo** (2, Fire) – Deal 8. If another Fire card played this turn → +4 damage + 2 Burn.
- **Flood** (2, Water) – Apply Wet to all enemies. Draw 1.
- **Toxic Bloom** (2, Plant) – Deal 6 + 2 Poison. If Rooted → also Vulnerable.
- **Chain Lightning** (2, Thunder) – Deal 7. If Wet/Shocked → hit second enemy for 5.
- **Void Drain** (2, Void) – Deal 6. Heal for half the damage.
- **Soul Link** (1, Neutral) – You and an ally both gain 4 Block.
- **Bleeding Cut** (1) – Deal 5 + 2 Bleeding.

### Rare
- **Inferno** (3, Fire) – 12 damage + 3 Burn to all enemies.
- **Monsoon** (3, Water) – Wet + Weak to all enemies. Gain 8 Block.
- **Overgrowth** (3, Plant) – 3 Poison + Rooted. Heal all allies 5.
- **Thunder God** (3, Thunder) – 15 damage (25 if Wet).
- **Abyssal Grasp** (2, Void) – 9 damage + Cursed. Gain 1 Energy if another Void card in hand.
- **Phoenix Feather** (3, Tier IV) – Revive a dead ally at 30% HP (once per run).
- **Slime Armor** (2) – Gain 10 Block. Attacker gets 1 Poison.

---

## 12. Relics (Examples)

- **Ember Amulet** – Fire cards cost 1 less (min 0)
- **Deep Root** – Plant cards apply +1 Poison
- **Storm Crown** – Thunder cards draw 1 when played
- **Void Heart** – Playing a Void card gives 2 Block
- **Shared Pulse** (Co-op) – When you heal an ally, you also heal for half

---

## 13. UI Screens (Visual Representations)

### 13.1 Combat Screen

```
┌─────────────────────────────────────────────────────────────────────┐
│  FLOOR 3 – Elite Fight                          Timer / Round 4     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│          ┌──────────┐  ┌──────────┐  ┌──────────┐                   │
│          │ Enemy 1  │  │ Enemy 2  │  │ Enemy 3  │                   │
│          │  HP bar  │  │  HP bar  │  │  HP bar  │                   │
│          │ Statuses │  │ Statuses │  │ Statuses │                   │
│          │ Intent   │  │ Intent   │  │ Intent   │                   │
│          └──────────┘  └──────────┘  └──────────┘                   │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│   PLAYER 1          PLAYER 2          PLAYER 3          PLAYER 4    │
│  ┌──────────┐     ┌──────────┐     ┌──────────┐     ┌──────────┐   │
│  │ Portrait │     │ Portrait │     │ Portrait │     │ Portrait │   │
│  │ HP / Max │     │ HP / Max │     │ HP / Max │     │ HP / Max │   │
│  │ Block    │     │ Block    │     │ Block    │     │ Block    │   │
│  │ Energy   │     │ Energy   │     │ Energy   │     │ Energy   │   │
│  │ Statuses │     │ Statuses │     │ Statuses │     │ Statuses │   │
│  │ Ready ✓  │     │          │     │ Ready ✓  │     │          │   │
│  └──────────┘     └──────────┘     └──────────┘     └──────────┘   │
│                                                                     │
│  [Your Hand – big and clear]                                        │
│  ┌────┐ ┌────┐ ┌────┐ ┌────┐ ┌────┐                                │
│  │Card│ │Card│ │Card│ │Card│ │Card│   Energy: ● ● ●                │
│  └────┘ └────┘ └────┘ └────┘ └────┘   [End Turn]                   │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 13.2 Card Appearance

**Normal in hand:**
```
┌─────────────────────┐
│  NAME          2    │  ← Energy cost
│ ─────────────────── │
│                     │
│      [ITEM ICON]    │  ← Big central item
│                     │
│  Short description  │
│  goes here.         │
│                     │
│  FIRE  ·  TIER II   │
└─────────────────────┘
```

**Hovered / Selected:**
- Card lifts and grows ~15-20%
- Soft glow matching element color (Fire = orange, Water = blue, Plant = green, Thunder = yellow, Void = purple)
- Valid targets highlight (red = enemy, green = ally)

**When Played:**
- Flies toward target with element-colored trail and impact effect

### 13.3 Reward Screen

```
┌────────────────────────────────────────────────────────────┐
│                     VICTORY!                               │
│                +48 Gold   +1 Pack Token                    │
├────────────────────────────────────────────────────────────┤
│                                                            │
│          Choose 1 Card                                     │
│                                                            │
│     ┌─────────┐    ┌─────────┐    ┌─────────┐             │
│     │ Card 1  │    │ Card 2  │    │ Card 3  │             │
│     │         │    │         │    │         │             │
│     └─────────┘    └─────────┘    └─────────┘             │
│                                                            │
│     [ Skip ]              [ Open Pack instead ]            │
└────────────────────────────────────────────────────────────┘
```

### 13.4 Shop Screen

```
┌────────────────────────────────────────────────────────────┐
│  SHOP                          Your Gold: 127              │
├────────────────────────────────────────────────────────────┤
│                                                            │
│  PACKS                          RELICS                     │
│  ┌──────────┐  ┌──────────┐    ┌──────────┐ ┌──────────┐  │
│  │ Normal   │  │ Rare     │    │ Relic 1  │ │ Relic 2  │  │
│  │ Pack     │  │ Pack     │    │          │ │          │  │
│  │ 50 Gold  │  │ 90 Gold  │    │ 120 Gold │ │ 150 Gold │  │
│  └──────────┘  └──────────┘    └──────────┘ └──────────┘  │
│                                                            │
│  SERVICES                                                  │
│  ┌──────────────────┐  ┌──────────────────┐               │
│  │ Remove a Card    │  │ Upgrade a Card   │               │
│  │ 75 Gold          │  │ 90 Gold          │               │
│  └──────────────────┘  └──────────────────┘               │
│                                                            │
│                      [ Leave Shop ]                        │
└────────────────────────────────────────────────────────────┘
```

### 13.5 Rest Site

```
┌────────────────────────────────────────────────────────────┐
│                     REST SITE                              │
├────────────────────────────────────────────────────────────┤
│                                                            │
│     ┌─────────────────┐     ┌─────────────────┐           │
│     │                 │     │                 │           │
│     │   Heal 30%      │     │  Upgrade Card   │           │
│     │                 │     │                 │           │
│     └─────────────────┘     └─────────────────┘           │
│                                                            │
│     ┌─────────────────┐     ┌─────────────────┐           │
│     │                 │     │                 │           │
│     │  Remove Card    │     │  Buy Small Pack │           │
│     │  (costs gold)   │     │  (costs gold)   │           │
│     └─────────────────┘     └─────────────────┘           │
│                                                            │
│                      [ Continue ]                          │
└────────────────────────────────────────────────────────────┘
```

### 13.6 Map Screen

```
┌─────────────────────────────────────────────────────────────────────┐
│  FLOOR 3 of 6                          Gold: 142    Pack Tokens: 1  │
│  Mode: Co-op                                                            │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│                          ●  Boss                                    │
│                         / \                                         │
│                        /   \                                        │
│               ● Elite     ● Event                                   │
│              /   \       /                                          │
│             /     \     /                                           │
│      ● Battle   ● Shop   ● Rest                                     │
│     /       \                                                       │
│    /         \                                                      │
│ ● Start                                                              │
│                                                                     │
│  Legend:                                                            │
│  ● Battle    ◆ Elite    ★ Event    $ Shop    ♥ Rest    ☠ Boss      │
│                                                                     │
│              [ View Deck ]          [ View Relics ]                 │
└─────────────────────────────────────────────────────────────────────┘
```

### 13.7 Main Menu

```
┌─────────────────────────────────────────────────────────────────────┐
│                                                                     │
│                         ELEMENTAL RUN                               │
│                                                                     │
│                      [  Start Run  ]                                │
│                                                                     │
│                   [  Continue Run  ]                                │
│                                                                     │
│                   [  Card Collection ]                              │
│                                                                     │
│                   [  Settings  ]                                    │
│                                                                     │
│                   [  Credits  ]                                     │
│                                                                     │
│         Players:  ● ● ● ○     (1–4)                                 │
│         Mode:     Co-op  /  Competitive                             │
│                                                                     │
│              Version 0.1          [ Quit ]                          │
└─────────────────────────────────────────────────────────────────────┘
```

### 13.8 Run Summary

```
┌─────────────────────────────────────────────────────────────────────┐
│                                                                     │
│                     RUN COMPLETE                                    │
│                                                                     │
│               Floor Reached: 6 / 6                                  │
│               Result: VICTORY                                       │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Player 1          Player 2          Player 3          Player 4     │
│  Score: 1840       Score: 1620       Score: 1510       Score: 1390  │
│  Damage: 842       Damage: 710       Damage: 680       Damage: 590  │
│  Cards: 23         Cards: 21         Cards: 19         Cards: 18    │
│  Gold: 310         Gold: 280         Gold: 245         Gold: 210    │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Unlocks:                                                           │
│  • New Starter Card: “Spark Bolt”                                   │
│  • New Relic: “Ember Amulet”                                        │
│  • New Card Back                                                    │
│                                                                     │
│         [ Return to Menu ]          [ View Full Stats ]             │
└─────────────────────────────────────────────────────────────────────┘
```

### 13.9 Lobby (full layout also in Section 3)

```
┌─────────────────────────────────────────────────────────────────────┐
│                         ELEMENTAL RUN – LOBBY                       │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  Host: PlayerOne                                    Room Code: 7K2P │
│                                                                     │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐ │
│  │  PlayerOne  │  │  PlayerTwo  │  │   Empty     │  │   Empty     │ │
│  │   (Host)    │  │   Ready ✓   │  │  + Invite   │  │  + Invite   │ │
│  │   Ready ✓   │  │             │  │             │  │             │ │
│  └─────────────┘  └─────────────┘  └─────────────┘  └─────────────┘ │
│                                                                     │
│  Mode:  ( ) Co-op    (•) Competitive                                │
│  Difficulty:  Normal  ▼                                             │
│                                                                     │
│  [ Invite Friends ]          [ Copy Room Code ]                     │
│                                                                     │
│  [ Start Run ]  (only Host, requires all ready)                     │
│  [ Leave Lobby ]                                                    │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 14. Rest Site Options
- Heal 30% of max HP
- Upgrade 1 card
- Remove 1 card (costs gold)
- Buy a small pack (costs gold)

---

## 15. Design Pillars

1. **Simultaneous turns** keep multiplayer snappy.
2. **Elements + Statuses** create meaningful deckbuilding and in-fight decisions.
3. **Pack opening** is the core reward fantasy.
4. **Permanent death** creates tension, rare revives create hope.
5. **Both Co-op and Competitive** are fully supported with the same systems.
6. **Targeting allies** makes support cards feel great in Co-op.
7. **Simple & reliable multiplayer join** via Room Code + Invite Link.

---

*Document version 1.3 – Added Player Count Difficulty Scaling*  
*Assets referenced from CardAssets.zip*
