using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [SerializeField] private Image frame, icon;
    [SerializeField] private TMP_Text costText, nameText, descriptionText, infoText;

    public void Show(CardData card)
    {
        costText.text = card.energyCost.ToString();
        nameText.text = card.cardName;
        descriptionText.text = card.description.Trim();
        infoText.text = $"{card.element} · Tier {card.tier}";

        icon.sprite = card.icon;
        icon.enabled = card.icon != null;

        frame.sprite = card.background;
    }
}
