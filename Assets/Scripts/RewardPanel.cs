using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardPanel : MonoBehaviour
{
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform cardRow;
    [SerializeField] private Button skipButton;
    [SerializeField] private TMP_Text titleText;

    private Action<int> onPick;

    private void Awake() => skipButton.onClick.AddListener(() => Pick(-1));

    public void Show(CardData[] cards, Action<int> pick)
    {
        gameObject.SetActive(true);
        onPick = pick;
        titleText.text = "VICTORY! Choose 1 card";
        skipButton.interactable = true;
        Clear();

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            CardView view = Instantiate(cardPrefab, cardRow);
            view.transform.localScale = Vector3.one * 1.3f;
            ((RectTransform)view.transform).anchoredPosition = new Vector2((i - 1) * 260, 0);
            view.Show(cards[i]);
            view.GetComponent<Button>().onClick.AddListener(() => Pick(index));
        }
    }

    private void Pick(int index)
    {
        Clear();
        skipButton.interactable = false;
        titleText.text = "Waiting for other players...";
        onPick(index);
    }

    private void Clear()
    {
        foreach (Transform child in cardRow)
            Destroy(child.gameObject);
    }
}
