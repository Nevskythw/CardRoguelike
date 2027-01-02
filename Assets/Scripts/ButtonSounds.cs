using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSounds : MonoBehaviour
{
    [SerializeField] private AudioClip hover, click;

    private void Start()
    {
        var source = gameObject.AddComponent<AudioSource>();

        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            button.onClick.AddListener(() => source.PlayOneShot(click));

            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ =>
            {
                if (button.interactable)
                    source.PlayOneShot(hover);
            });
            button.gameObject.AddComponent<EventTrigger>().triggers.Add(enter);
        }
    }
}
