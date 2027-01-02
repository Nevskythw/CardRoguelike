using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Card Database")]
public class CardDatabase : ScriptableObject
{
    [SerializeField] private CardData[] cards;

    public CardData GetCard(int id) => cards[id];
    public int GetId(CardData card) => Array.IndexOf(cards, card);
    public int Count => cards.Length;
}
