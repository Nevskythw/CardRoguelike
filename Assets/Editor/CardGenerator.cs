using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class CardGenerator
{
    // Targets: E enemy, AE all enemies, S self, P any player, AP all players
    // Effects: D damage, B block, H heal, C draw, N energy, status name. ~ = on yourself

    private static readonly (string art, Element element, string[] cards)[] Table =
    {
        ("Attack", Element.Neutral, new[] { "Strike;1;E;D6", "Sweep;2;AE;D4", "Heavy Blow;2;E;D14", "Executioner;3;E;D24" }),
        ("Defense", Element.Neutral, new[] { "Defend;1;P;B5", "Brace;1;S;B8,C1", "Shield Wall;2;AP;B8", "Fortress;3;AP;B14" }),
        ("Heal", Element.Neutral, new[] { "Simple Mend;1;P;H6", "First Aid;1;P;H5,C1", "Group Prayer;2;AP;H6", "Miracle;3;AP;H12" }),
        ("Fire", Element.Fire, new[] { "Ember Slash;1;E;D6,Burn1", "Blazing Combo;2;E;D10,Burn2", "Inferno;3;AE;D12,Burn3", "Cataclysm;3;AE;D16,Burn4" }),
        ("Water", Element.Water, new[] { "Tidal Guard;1;P;B5,~Wet1", "Flood;2;AE;Wet1,C1", "Monsoon;3;AE;Wet1,Weak1,B8", "Tsunami;3;AE;D14,Wet2" }),
        ("Plant", Element.Plant, new[] { "Vine Whip;1;E;D5,Rooted1", "Toxic Bloom;2;E;D6,Poison2", "Overgrowth;3;AE;Poison3,Rooted1,H5", "World Tree;3;AP;H8,B8" }),
        ("Thunder", Element.Thunder, new[] { "Spark Bolt;1;E;D4,Shocked1", "Chain Lightning;2;AE;D6", "Thunder God;3;E;D15", "Tempest;3;AE;D12,Shocked1" }),
        ("Void", Element.Void, new[] { "Shadow Poke;1;E;D5", "Void Drain;2;E;D6,H3", "Abyssal Grasp;2;E;D9,Weak1", "Oblivion;3;E;D26,~Vulnerable2" }),
        ("Earth", Element.Earth, new[] { "Wooden Shield;1;P;B7", "Rock Throw;1;E;D7", "Stone Skin;2;S;B14", "Earthquake;3;AE;D14,Vulnerable1" }),
        ("Bleeding", Element.Neutral, new[] { "Bleeding Cut;1;E;D5,Bleeding2", "Rend;2;E;D8,Bleeding3", "Blood Rain;2;AE;Bleeding3", "Crimson Harvest;3;AE;D10,Bleeding4" }),
        ("Poison", Element.Plant, new[] { "Poison Dart;1;E;D3,Poison2", "Venom Cloud;2;AE;Poison2", "Plague;2;E;Poison6", "Pandemic;3;AE;Poison5" }),
        ("Charm", Element.Neutral, new[] { "Lucky Charm;0;S;C1", "Taunt;1;E;Weak2", "Inspire;1;P;C2", "Enthrall;2;AE;Weak2" }),
        ("Cloud", Element.Water, new[] { "Mist;1;S;B6,C1", "Drizzle;1;AE;Wet1", "Fog Bank;2;AP;B7", "Eye of the Storm;3;AP;B10,C1" }),
        ("Demon", Element.Void, new[] { "Dark Pact;0;S;~Vulnerable1,N1", "Hex;1;E;Vulnerable2", "Hellfire;2;AE;D8,Burn2", "Demon Lord;3;E;D30,~Bleeding2" }),
        ("Light", Element.Neutral, new[] { "Glimmer;0;P;H3", "Holy Light;1;P;H9", "Radiance;2;AP;H5,B5", "Judgement;3;E;D20,Vulnerable2" }),
        ("Moon", Element.Void, new[] { "Moonbeam;1;E;D7", "Lunar Veil;1;P;B6,H2", "Eclipse;2;AE;D7,Weak1", "Full Moon;3;AP;H8,C1" }),
        ("Slime", Element.Plant, new[] { "Goo Shot;1;E;D4,Weak1", "Slime Armor;2;S;B10", "Acid Splash;2;AE;D5,Poison1", "King Slime;3;AE;D10,Weak2" }),
        ("Soul", Element.Neutral, new[] { "Soul Link;1;P;~B4,B4", "Siphon;1;E;D4,H3", "Soul Burst;2;AE;D9", "Reaper;3;E;D18,H9" }),
        ("Sound", Element.Neutral, new[] { "Shout;1;AE;Vulnerable1", "War Song;1;AP;B4", "Sonic Boom;2;AE;D8", "Symphony;3;AP;C2,B6" }),
        ("Sun", Element.Fire, new[] { "Sunray;1;E;D8", "Warmth;1;P;H5,B3", "Solar Flare;2;AE;D7,Burn1", "Supernova;3;AE;D20,~Burn2" })
    };

    [MenuItem("Tools/Generate Cards")]
    private static void Generate()
    {
        var all = new List<CardData>();
        foreach (var (art, element, cards) in Table)
            for (int i = 0; i < cards.Length; i++)
                all.Add(Build(art, element, i + 1, cards[i]));

        string guid = AssetDatabase.FindAssets("t:CardDatabase")[0];
        var database = AssetDatabase.LoadAssetAtPath<CardDatabase>(AssetDatabase.GUIDToAssetPath(guid));
        var serialized = new SerializedObject(database);
        var list = serialized.FindProperty("cards");
        list.arraySize = all.Count;
        for (int i = 0; i < all.Count; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
        serialized.ApplyModifiedProperties();

        AssetDatabase.SaveAssets();
        Debug.Log($"Generated {all.Count} cards");
    }

    private static CardData Build(string art, Element element, int tier, string spec)
    {
        string[] parts = spec.Split(';');
        string path = $"Assets/Data/Cards/{parts[0]}.asset";

        var card = AssetDatabase.LoadAssetAtPath<CardData>(path);
        if (card == null)
        {
            card = ScriptableObject.CreateInstance<CardData>();
            AssetDatabase.CreateAsset(card, path);
        }

        card.cardName = parts[0];
        card.energyCost = int.Parse(parts[1]);
        card.tier = tier;
        card.element = element;
        card.target = parts[2] switch
        {
            "E" => CardTarget.Enemy,
            "AE" => CardTarget.AllEnemies,
            "S" => CardTarget.Self,
            "P" => CardTarget.AnyPlayer,
            _ => CardTarget.AllPlayers
        };

        var effects = new List<CardEffect>();
        var lines = new List<string>();
        foreach (string token in parts[3].Split(','))
        {
            var effect = new CardEffect { onCaster = token.StartsWith("~") };
            string text = token.TrimStart('~');
            int split = text.IndexOfAny("0123456789".ToCharArray());
            string key = text.Substring(0, split);
            effect.amount = int.Parse(text.Substring(split));
            effect.type = key switch
            {
                "D" => EffectType.Damage,
                "B" => EffectType.Block,
                "H" => EffectType.Heal,
                "C" => EffectType.Draw,
                "N" => EffectType.GainEnergy,
                _ => EffectType.ApplyStatus
            };
            if (effect.type == EffectType.ApplyStatus)
                effect.status = Enum.Parse<StatusType>(key);
            effects.Add(effect);
            lines.Add(Describe(effect, card.target));
        }

        card.effects = effects.ToArray();
        card.description = string.Join(" ", lines);
        card.type =
            effects.Exists(e => e.type == EffectType.Damage) ? CardType.Attack :
            effects.Exists(e => e.type == EffectType.Heal) ? CardType.Heal :
            effects.Exists(e => e.type == EffectType.Block) ? CardType.Defense :
            effects.Exists(e => e.type == EffectType.ApplyStatus) ? CardType.Status :
            CardType.Skill;

        card.background = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Cards/RPG/{art}_Card_{tier}.png");
        EditorUtility.SetDirty(card);
        return card;
    }

    private static string Describe(CardEffect effect, CardTarget target)
    {
        int n = effect.amount;
        bool all = target == CardTarget.AllPlayers;
        bool ally = target == CardTarget.AnyPlayer && !effect.onCaster;
        string foes = target == CardTarget.AllEnemies ? " to all" : "";

        return effect.type switch
        {
            EffectType.Damage => $"Deal {n} damage{foes}.",
            EffectType.Block => all ? $"All gain {n} Block." : ally ? $"Give {n} Block." : $"Gain {n} Block.",
            EffectType.Heal => all ? $"Heal all {n}." : ally ? $"Heal {n}." : $"Heal yourself {n}.",
            EffectType.Draw => $"Draw {n}.",
            EffectType.GainEnergy => $"Gain {n} Energy.",
            _ => effect.onCaster ? $"Gain {n} {effect.status}." : $"Apply {n} {effect.status}{foes}."
        };
    }
}
