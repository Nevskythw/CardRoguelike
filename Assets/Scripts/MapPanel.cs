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
    [SerializeField] private Sprite fightIcon, eliteIcon, restIcon, bossIcon, youIcon;

    private static readonly Color Gold = new Color32(255, 200, 80, 255);
    private readonly List<GameObject> spawned = new();
    private readonly List<Button> nodes = new();

    public void Show(int[] map, int floor, int lane, Action<int> vote)
    {
        gameObject.SetActive(true);
        titleText.text = "Vote for the next room";
        foreach (GameObject old in spawned) Destroy(old);
        spawned.Clear();
        nodes.Clear();

        int floors = map.Length / 3;

        // Trails first, so the icons are drawn on top
        for (int f = 1; f < floors; f++)
            for (int from = 0; from < 3; from++)
                for (int to = 0; to < 3; to++)
                {
                    if (!Exists(f, from, floors) || !Exists(f + 1, to, floors))
                        continue;
                    if (!Connected(f, from, to, floors))
                        continue;

                    bool open = f + 1 == floor && from == lane;
                    DrawTrail(Position(f, from, floors), Position(f + 1, to, floors), open);
                }

        for (int f = 1; f <= floors; f++)
            for (int l = 0; l < 3; l++)
            {
                if (!Exists(f, l, floors))
                    continue;

                var type = (NodeType)map[(f - 1) * 3 + l];
                bool here = f == floor - 1 && l == lane;
                bool reachable = f == floor && Connected(f - 1, lane, l, floors);
                AddNode(type, Position(f, l, floors), here, reachable, f < floor, l, vote);
            }
    }

    // The first and last floors have a single room, in the middle
    private static bool Exists(int f, int l, int floors) => (f > 1 && f < floors) || l == 1;

    // Same rule the host uses to check votes
    private static bool Connected(int f, int from, int to, int floors) => f + 1 == floors || Mathf.Abs(from - to) <= 1;

    private static Vector2 Position(int f, int l, int floors)
    {
        var position = new Vector2((f - (floors + 1) / 2f) * 300, (l - 1) * 230 - 40);

        // A little unevenness, identical on every player's screen
        if (f > 1 && f < floors)
            position += new Vector2(Mathf.Sin(f * 7 + l * 13) * 40, Mathf.Cos(f * 11 + l * 5) * 40);
        return position;
    }

    private void DrawTrail(Vector2 from, Vector2 to, bool open)
    {
        float length = Vector2.Distance(from, to);
        for (float d = 70; d < length - 60; d += 26)
        {
            var dot = new GameObject("Dot", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)dot.transform;
            rect.SetParent(transform, false);
            rect.sizeDelta = Vector2.one * (open ? 10 : 7);
            rect.anchoredPosition = Vector2.MoveTowards(from, to, d);

            var image = dot.GetComponent<Image>();
            image.color = open ? Gold : new Color(1, 1, 1, .2f);
            image.raycastTarget = false;
            spawned.Add(dot);
        }
    }

    private void AddNode(NodeType type, Vector2 position, bool here, bool reachable, bool past, int choice, Action<int> vote)
    {
        Button node = Instantiate(nodeTemplate, transform);
        node.gameObject.SetActive(true);
        spawned.Add(node.gameObject);
        nodes.Add(node);
        ((RectTransform)node.transform).anchoredPosition = position;

        Color color = type switch
        {
            NodeType.Elite => new Color32(240, 80, 90, 255),
            NodeType.Rest => new Color32(120, 220, 130, 255),
            NodeType.Boss => Gold,
            _ => Color.white
        };
        if (here)
            color = new Color32(90, 240, 210, 255);
        else if (!reachable)
            color.a = past ? .25f : .6f;

        node.image.sprite = here ? youIcon : type switch
        {
            NodeType.Elite => eliteIcon,
            NodeType.Rest => restIcon,
            NodeType.Boss => bossIcon,
            _ => fightIcon
        };
        node.image.color = color;
        node.transform.localScale = Vector3.one * (reachable ? 1.25f : 1);
        node.interactable = reachable;

        TMP_Text label = node.GetComponentInChildren<TMP_Text>();
        label.text = here ? "You are here" : type.ToString();
        label.color = color;

        node.onClick.AddListener(() =>
        {
            titleText.text = "Waiting for other players...";
            foreach (Button b in nodes) b.interactable = false;
            node.transform.localScale = Vector3.one * 1.5f;
            vote(choice);
        });
    }
}
