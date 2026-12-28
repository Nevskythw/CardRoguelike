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

## 4. Starting Origins (Decided)

At the beginning of every run, each player chooses an **Origin**.  
This gives immediate identity and a slightly different starting deck.

### Available Origins (starting set)

| Origin            | Element Focus | Starter Deck Theme                          | Playstyle                  |
|-------------------|---------------|---------------------------------------------|----------------------------|
| Ember Initiate    | Fire          | Aggressive attacks + Burn                   | High damage, statuses      |
| Tide Walker       | Water         | Defense + Wet setup                         | Control & setup            |
| Grove Keeper      | Plant         | Poison + healing + Rooted                   | Sustain & attrition        |
| Storm Caller      | Thunder       | Fast damage + Shocked                       | Burst & chaining           |
| Void Touched      | Void          | Risky high-reward cards                     | High risk / high reward    |

Each Origin starts with **7 cards**:
- 4–5 basic Neutral cards (simple Attack / Defense / Heal)
- 2–3 themed cards that match the Origin

Players can unlock additional Origins later through meta-progression.

---

## 5. Card Upgrade System (Decided)

Upgrading a card uses one of these three improvement types (the game chooses the most appropriate one for that card):

1. **Reduce Energy Cost by 1** (minimum 0)
2. **Increase numbers** (damage, Block, heal, status intensity, etc.)
3. **Add a small extra effect** (draw 1, gain 1 Energy, apply a bonus status, etc.)

Examples:
- Ember Slash (1 Energy, 6 damage + 1 Burn)  
  → Upgraded: still 1 Energy, 9 damage + 2 Burn
- Tidal Guard (1 Energy, 5 Block)  
  → Upgraded: 0 Energy, 5 Block
- Vine Whip (1 Energy, 5 damage + Rooted)  
  → Upgraded: 1 Energy, 5 damage + Rooted + draw 1 card

Upgrades are permanent for the rest of the run.  
A card can normally be upgraded only once.

---

## 6. Meta-Progression (Decided)

After every run (win or lose) players earn progress that unlocks new content for future runs.

### What can be unlocked
- New **Origins**
- New cards that can appear in packs
- New **Relics**
- New card backs / cosmetics
- Optional difficulty modifiers (for players who want harder runs)

### Design Goals
- Every run should feel like it gave you *something*
- Progression should not make early runs feel weak
- Avoid permanent stat boosts that cause power creep
- Keep the unlock pool meaningful but not overwhelming

---

## 7. Run Structure (6 Floors)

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

## 8. Enemy Design (Decided)

### Enemy Counts
| Fight Type | Base Enemies          | Notes                                      |
|------------|-----------------------|--------------------------------------------|
| Normal     | 2–3                   | At 4 players: occasionally +1 extra enemy  |
| Elite      | 1–2 stronger enemies  | At 4 players: occasionally +1 extra enemy  |
| Boss       | 1 main boss           | Sometimes appears with 1 add on later floors |

**Important:** Enemy *count* is not multiplied by player count.  
Instead, enemy **HP and Damage** scale with the number of players (see Section 3.1).

### Intents
Enemies clearly telegraph their next action with icons + numbers:
- Attack (shows damage)
- Defend / Gain Block
- Apply Status (Burn, Poison, Wet, etc.)
- Buff themselves
- Special / Summon

### Element Identity
Most enemies belong to an element and follow the same counter system as player cards.

### Example Enemy Archetypes

| Name            | Element  | Role                        | Signature Behavior                  | Weakness    |
|-----------------|----------|-----------------------------|-------------------------------------|-------------|
| Ember Hound     | Fire     | Aggressive                  | Applies Burn on hit                 | Water       |
| Tide Spawn      | Water    | Defensive / Setup           | Applies Wet + gains Block           | Thunder     |
| Vine Crawler    | Plant    | Attrition                   | Applies Poison + Rooted             | Fire        |
| Storm Wisp      | Thunder  | Fast burst                  | Applies Shocked, hits multiple      | Earth       |
| Stone Golem     | Earth    | Tank                        | High Block, slow heavy attacks      | Plant/Water |
| Void Shade      | Void     | High risk                   | Ignores some Block, self-damages    | Slight all  |
| Slime Blob      | Neutral  | Annoyance                   | Splits or applies random status     | —           |
| Bleeding Bat    | Neutral  | Pressure                    | Applies Bleeding                    | —           |

### Boss Philosophy
Bosses are not just bigger numbers. Each boss has at least one **unique mechanic**, for example:
- Summons adds every few turns
- Applies a party-wide status at the start of its turn
- Gains strength when hit by a certain element
- Has a charge-up attack that must be interrupted
- Changes pattern at 50% HP

This makes late-game fights memorable and forces the group to adapt.

---

## 9. Events (Decided)

Events are special map nodes that create risk, reward, and multiplayer interaction.  
The game leans heavily into **gambling and risk/reward** decisions.

### Event Pool Size
8–12 distinct events (enough variety without being overwhelming).

### Event Categories
- **Risk / Reward (Gamble)** – High variance outcomes
- **Choice** – Clear meaningful options
- **Combat Event** – Optional hard fight for better loot
- **Group Interaction** – Involves multiple players
- **Story / Flavor** – Light narrative with a small reward

### Multiplayer Rules (Very Clear)

Events are marked as one of two types:

**Group Event**
- Everyone discusses and then votes.
- Majority wins. In case of a tie, the player who landed on the node breaks the tie.
- All players receive the consequences (good or bad) unless the event says otherwise.

**Personal Event**
- Only the player who entered the node makes the decision.
- Only that player receives the main reward or penalty.
- Other players can still watch and give advice.

The event screen always clearly shows **“Group Decision”** or **“Personal Decision”** at the top.

### Starting Event List (Gambling-heavy)

1. **Cursed Chest** (Group)  
   Open the chest?  
   - Yes → Gain a rare card + all players get a random minor status  
   - No → Nothing happens

2. **Wounded Traveler** (Group)  
   - Help him → Party gains a random relic  
   - Rob him → Party gains gold + a card, but one random player becomes Cursed

3. **Elemental Shrine** (Personal)  
   Offer one card of a specific element.  
   - Success → Gain a powerful temporary buff for the rest of the floor  
   - Fail (wrong element) → Lose the card

4. **The Gambler** (Personal)  
   Pay 30 gold to roll a die:  
   - 1–2 → Lose 40 gold  
   - 3–4 → Gain a common card  
   - 5 → Gain a rare card  
   - 6 → Gain a relic

5. **Forbidden Library** (Group)  
   - Enter → Party gains 2 random cards, but one random player gets a Cursed card  
   - Leave → Nothing

6. **Blood Altar** (Group)  
   One player must volunteer to lose 25% max HP.  
   - If someone does → Party gains a strong relic  
   - If no one does → Nothing happens

7. **Mirror of Desire** (Personal)  
   Choose one card in your deck (or a teammate’s deck in Co-op).  
   Gain an exact copy of it.

8. **Ambush** (Group)  
   Forced elite-level fight.  
   Rewards are better than a normal elite.

9. **Wandering Merchant** (Group)  
   Special shop with 3 unique high-quality cards/relics at high prices.  
   Can also sell cards for extra gold.

10. **The Bargain** (Personal)  
    Gain a very powerful card that has a permanent downside for the rest of the run  
    (example: “At the start of your turn lose 2 HP” or “All your cards cost +1 Energy”).

11. **Double or Nothing** (Personal) – Extra gamble event  
    Risk all your current gold.  
    - 50% chance → Double your gold  
    - 50% chance → Lose all gold

12. **The Offering** (Group)  
    Everyone can discard one card.  
    For each card discarded, the party gains gold and a small chance of a relic.

---

## 10. Competitive Scoring (Decided)

In Competitive mode the player with the highest score at the end of the run wins.

### Scoring Formula

```
Final Score =
  (Damage Dealt × 1) +
  (Floors Reached × 150) +
  (Bosses Killed × 400) +
  (Elites Killed × 120) +
  (Gold Earned × 0.5) +
  (Cards Collected × 15) +
  (Healing Done × 0.3) –
  (Damage Taken × 0.2)
```

### Expected Score Range

| Type of Run                  | Approximate Score |
|-----------------------------|-------------------|
| Average / Decent run        | 1,800 – 2,800     |
| Strong / Very good run      | 3,200 – 4,200     |
| Excellent run               | 4,500 – 5,200     |
| Theoretical God-tier run    | ~5,500 – 5,800    |

### Tiebreakers (in order)
1. Highest Floors Reached
2. Most Bosses Killed
3. Highest Damage Dealt
4. Most Gold Earned

### Design Notes
- Surviving deeper is highly rewarded.
- Killing bosses is a major score swing.
- Aggressive play (damage + elites) is strongly rewarded.
- Economy and deckbuilding still contribute meaningfully.
- Light healing points + small damage-taken penalty prevent pure glass-cannon strategies from completely dominating.

---

## 11. Turn Structure (Simultaneous)

1. All living players take their turns **at the same time**.
2. Once every living player has finished, the **Enemy Turn** begins.
3. After the enemy turn → next round.

A “Ready” checkmark appears next to each player panel when they end their turn. Enemy turn only starts when all living players are ready.

---

## 12. Combat Rules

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

## 13. Economy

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

## 14. Card Anatomy

Every card has:

- **Name**
- **Energy Cost**
- **Tier** (I – IV)
- **Element** (Fire, Water, Plant, Thunder, Void, Earth, Neutral, etc.)
- **Type** (Attack, Defense, Heal, Status, Skill, etc.)
- **Short Description**
- **Item Icon** (the central graphic)

---

## 15. Element System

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

## 16. Status Effects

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

## 17. Example Cards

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

## 18. Relics (Decided)

Relics are permanent bonuses for the rest of the run.  
Players typically obtain **3–6 relics** in a full run.

### Rarity System

Every time a relic is awarded, its rarity is rolled independently:

| Rarity     | Chance | Power Level      |
|------------|--------|------------------|
| Common     | 40%    | Small but useful |
| Uncommon   | 30%    | Solid bonus      |
| Rare       | 18%    | Strong           |
| Epic       | 9%     | Very strong      |
| Legendary  | 3%     | Run-defining     |

Bosses, elites, events, and shops all use this same rarity table (no guaranteed high rarity from bosses).

### Relic List by Rarity

**Common (40%)**
- Ember Charm – Fire cards apply +1 Burn
- Tidal Stone – Water cards give +2 Block
- Living Root – Plant cards apply +1 Poison
- Storm Feather – Thunder cards draw 1 card when played
- Void Shard – Void cards gain +2 damage
- Iron Ring – Start every fight with 5 Block
- Lucky Coin – Gain 25 gold at the start of every floor
- Light Backpack – Hand size +1

**Uncommon (30%)**
- Blazing Core – Fire cards cost 1 less (min 0)
- Ocean Heart – Whenever you apply Wet, gain 3 Block
- Overgrown Seed – Poison deals damage twice as fast
- Thunder Crown – Shocked enemies take +50% damage
- Abyssal Lens – Void cards ignore Block
- Blood Contract – At the start of your turn, lose 2 HP and gain 1 Energy
- Mirror Badge – The first card you play each turn is played twice
- Shared Pulse – When you heal an ally, you also heal for half the amount

**Rare (18%)**
- Inferno Sigil – All your Attack cards apply 1 Burn
- Tide Sovereign – At the start of your turn, apply Wet to all enemies
- World Tree Fragment – Heal 4 HP whenever you play a Plant card
- Storm Tyrant – Thunder cards hit an additional random enemy for half damage
- Void Heart – Whenever you play a Void card, gain 1 Energy
- Phoenix Down – The first time you would die, heal to 30% HP instead (once per run)
- Gambler’s Soul – At the start of each floor, 50% chance to gain 50 gold or lose 20 gold
- Eternal Bond – Once per combat, you can play a card from an ally’s discard pile

**Epic (9%)**
- Eternal Flame – Fire cards are played twice
- Abyssal Crown – Void cards cost 0 Energy
- Primordial Seed – All Plant cards apply Rooted + Poison
- Stormlord’s Wrath – Thunder cards deal double damage to Wet targets
- Blood Pact – Gain 2 Energy every turn, but lose 4 HP every turn
- Mirror of Souls – At the start of combat, copy the most expensive card in an ally’s hand

**Legendary (3%)**
- Heart of the Elements – All elemental synergies are doubled
- Immortal Coil – Once per run, when you die, fully revive with all Energy and draw 5 cards
- Fortune’s Wheel – Every shop and reward node offers an extra relic choice
- Unity Crystal – All players share the effects of the next relic you pick up

### Meta-Progression: Personal Relic Collection

At the end of a run, each player may choose **1 relic** they obtained during that run and add it to their permanent personal collection.

At the start of future runs, a player may **pay gold** (or a small meta currency) to activate **maximum 1** relic from their personal collection for that run.

This creates long-term collection progress while keeping individual runs from becoming too overpowered.

---

## 19. UI Screens (Visual Representations)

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

## 20. Rest Site Options
- Heal 30% of max HP
- Upgrade 1 card
- Remove 1 card (costs gold)
- Buy a small pack (costs gold)

---

## 21. Design Pillars

1. **Simultaneous turns** keep multiplayer snappy.
2. **Elements + Statuses** create meaningful deckbuilding and in-fight decisions.
3. **Pack opening** is the core reward fantasy.
4. **Permanent death** creates tension, rare revives create hope.
5. **Both Co-op and Competitive** are fully supported with the same systems.
6. **Targeting allies** makes support cards feel great in Co-op.
7. **Simple & reliable multiplayer join** via Room Code + Invite Link.

---

*Document version 1.8 – Full Relics system with 5 rarities + personal collection*
*Assets referenced from CardAssets.zip*
