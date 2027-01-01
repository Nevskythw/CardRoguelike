using System;
using UnityEngine;

public enum Element
{
    Neutral,
    Fire,
    Water,
    Plant,
    Thunder,
    Void,
    Earth,
}

public enum CardType
{
    Attack,
    Defense,
    Heal,
    Status,
    Skill
}

public enum StatusType
{
    None,
    Burn,
    Poison,
    Wet,
    Rooted,
    Shocked,
    Weak,
    Vulnerable,
    Shielded,
    Bleeding,
    Curse
}

public enum CardTarget
{
    Self,
    AnyPlayer,
    AllPlayers,
    Enemy,
    AllEnemies
}

public enum EffectType
{
    Damage,
    Block,
    Heal,
    Draw,
    ApplyStatus,
    GainEnergy
}

[Serializable]
public struct CardEffect
{
    public EffectType type;
    public int amount;
    public StatusType status;  // only used by ApplyStatus
    public bool onCaster;      // affects you instead of the target
}

[CreateAssetMenu(menuName = "Cards/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    [TextArea] public string description;
    public int energyCost = 1;
    [Range(1, 4)] public int tier = 1;
    public Element element;
    public CardType type;
    public CardTarget target;
    public Sprite icon;
    public Sprite background;
    public CardEffect[] effects;
}
