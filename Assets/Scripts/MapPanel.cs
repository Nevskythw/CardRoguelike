using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum NodeType
{
    Fight,
    Elite,
    Rest,
    Boss
}

public class MapPanel : MonoBehaviour
{
    [SerializeField] private Button nodeTemplate;
    [SerializeField] private TMP_Text titleText;

    private readonly List<Button> nodes = new();

    public void Show(int[] map, int floor, int lane, Action<int> vote)
    {
        gameObject.SetActive(true);
        titleText.text = "Vote for the next room";
        foreach (Button old in nodes)
            Destroy(old.gameObject);
        nodes.Clear();

        int floors = map.Length / 3;
        for (int f = 1; f <= floors; f++)
            for (int l = 0; l < 3; l++)
            {
                if ((f == 1 || f == floors) && l != 1)
                    continue;

                Button node = Instantiate(nodeTemplate, transform);
                node.gameObject.SetActive(true);
                nodes.Add(node);
                ((RectTransform)node.transform).anchoredPosition = new Vector2((f - 3.5f) * 260, (l - 1) * 170);

                string label = ((NodeType)map[(f - 1) * 3 + l]).ToString();
                if (f == floor - 1 && l == lane)
                    label += "\nYou are here";
                node.GetComponentInChildren<TMP_Text>().text = label;
                node.interactable = f == floor && (f == floors || Mathf.Abs(l - lane) <= 1);

                int choice = l;
                node.onClick.AddListener(() =>
                {
                    titleText.text = "Waiting for other players...";
                    foreach (Button b in nodes)
                        b.interactable = false;
                    vote(choice);
                });
            }
    }
}
