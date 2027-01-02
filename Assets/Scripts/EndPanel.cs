using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText, infoText;
    [SerializeField] private TMP_Text[] columns;
    [SerializeField] private Button menuButton;

    private void Awake() => menuButton.onClick.AddListener(() => StartCoroutine(ReturnToMenu()));

    public void Show(string title, string info, string[] stats)
    {
        gameObject.SetActive(true);
        titleText.text = title;
        infoText.text = info;

        for (int i = 0; i < columns.Length; i++)
            columns[i].text = i < stats.Length ? stats[i] : "";
    }

    private IEnumerator ReturnToMenu()
    {
        var leaving = MainMenu.LeaveSession();
        yield return new WaitUntil(() => leaving.IsCompleted);

        NetworkManager network = NetworkManager.Singleton;
        if (network)
        {
            network.Shutdown();
            yield return new WaitWhile(() => network.ShutdownInProgress);
            Destroy(network.gameObject);
        }
        SceneManager.LoadScene("MainMenu");
    }
}
