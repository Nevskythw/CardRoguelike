using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const float Lift = 20;

    public void OnPointerEnter(PointerEventData data)
    {
        if (GetComponent<Button>().interactable)
            SetHeight(Lift);
    }

    public void OnPointerExit(PointerEventData data) => SetHeight(0);

    private void SetHeight(float y)
    {
        var rect = (RectTransform)transform;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
    }
}
