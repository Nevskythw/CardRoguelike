using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [SerializeField] private Image frame, window, icon;
    [SerializeField] private TMP_Text costText, nameText, descriptionText, infoText;

    public void Show(CardData card)
    {
        costText.text = card.energyCost.ToString();
        nameText.text = card.cardName;
        descriptionText.text = card.description.Trim();
        infoText.text = $"{card.element} · Tier {card.tier}";

        icon.sprite = card.icon;
        icon.enabled = card.icon != null;

        frame.color = ElementColor(card.element);
        window.color = Color.Lerp(frame.color, Color.black, .4f);
    }

    private static Color ElementColor(Element element) => element switch
    {
        Element.Fire => new Color32(200, 80, 40, 255),
        Element.Water => new Color32(50, 110, 200, 255),
        Element.Plant => new Color32(60, 140, 70, 255),
        Element.Thunder => new Color32(200, 170, 40, 255),
        Element.Void => new Color32(120, 70, 170, 255),
        Element.Earth => new Color32(130, 95, 60, 255),
        _ => new Color32(110, 110, 125, 255)
    };
}
