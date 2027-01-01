using UnityEngine;

public class HandPreview : MonoBehaviour
{
    [SerializeField] private CardDatabase database;
    [SerializeField] private CardView cardPrefab;

    private void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            CardView view = Instantiate(cardPrefab, transform);
            ((RectTransform)view.transform).anchoredPosition = new Vector2(-480 + i * 240, 0);
            view.Show(database.GetCard(i));
        }
    }
}
