using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button openButton, backButton;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private static readonly Vector2Int[] Sizes =
    {
        new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440)
    };

    private void Start()
    {
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(Sizes.Select(s => $"{s.x} x {s.y}").ToList());

        volumeSlider.value = PlayerPrefs.GetFloat("volume", 0.8f);
        fullscreenToggle.isOn = PlayerPrefs.GetInt("fullscreen", 0) == 1;
        resolutionDropdown.value = PlayerPrefs.GetInt("resolution", 0);
        AudioListener.volume = volumeSlider.value;
        ApplyScreen();

        openButton.onClick.AddListener(() => panel.SetActive(true));
        backButton.onClick.AddListener(() =>
        {
            PlayerPrefs.Save();
            panel.SetActive(false);
        });

        volumeSlider.onValueChanged.AddListener(value =>
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("volume", value);
        });
        fullscreenToggle.onValueChanged.AddListener(_ => ApplyScreen());
        resolutionDropdown.onValueChanged.AddListener(_ => ApplyScreen());
    }

    private void ApplyScreen()
    {
        bool full = fullscreenToggle.isOn;
        int index = resolutionDropdown.value;
        PlayerPrefs.SetInt("fullscreen", full ? 1 : 0);
        PlayerPrefs.SetInt("resolution", index);

        Screen.SetResolution(Sizes[index].x, Sizes[index].y, full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
    }
}
