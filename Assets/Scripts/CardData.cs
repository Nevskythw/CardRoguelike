using System;
using UnityEngine;

public enum CardTarget
{
    Self,
    Ally,
    AllAllies,
    Enemy,
    AllEnemies
}

public enum EffectType
{
    Damage,
    Block,
    Heal,
    Draw
}

[Serializable]
public struct CardEffect
{
    public EffectType type;
    public int amount;
}

[CreateAssetMenu(menuName = "Cards/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    [TextArea] public string description;
    public int energyCost = 1;
    public CardTarget target;
    public CardEffect[] effects;
}
