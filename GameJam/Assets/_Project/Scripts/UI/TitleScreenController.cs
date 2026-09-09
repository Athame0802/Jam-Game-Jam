using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>타이틀 화면 입력과 시작/종료 전환을 담당합니다.</summary>
public sealed class TitleScreenController : MonoBehaviour
{
    [SerializeField] private string openingSceneName = "OpeningCutscene";
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private Button startButton;
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.45f;

    private bool isStarting;

    private void Start()
    {
        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
            fadeOverlay.blocksRaycasts = true;
            StartCoroutine(Fade(1f, 0f, false));
        }

        if (startButton != null)
            startButton.Select();
    }

    private void Update()
    {
        if (isStarting) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            StartGame();
        else if (Input.GetKeyDown(KeyCode.Escape))
            QuitGame();
    }

    public void StartGame()
    {
        if (isStarting) return;
        isStarting = true;

        // ScriptableObject 데이터는 씬 전환 후에도 남으므로 새 게임 시작 시 명시적으로 초기화합니다.
        if (playerCurrent != null)
            playerCurrent.ResetProgress();
        else
            Debug.LogWarning("PlayerCurrent가 연결되지 않아 새 게임 진행도를 초기화하지 못했습니다.", this);

        if (startButton != null)
            startButton.interactable = false;

        if (fadeOverlay != null)
            StartCoroutine(Fade(0f, 1f, true));
        else
            LoadOpeningScene();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ToggleHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(!helpPanel.activeSelf);
    }

    private System.Collections.IEnumerator Fade(float from, float to, bool loadAfter)
    {
        fadeOverlay.blocksRaycasts = true;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        fadeOverlay.alpha = to;
        fadeOverlay.blocksRaycasts = to > 0.01f;

        if (loadAfter)
            LoadOpeningScene();
    }

    private void LoadOpeningScene()
    {
        if (Application.CanStreamedLevelBeLoaded(openingSceneName))
            SceneManager.LoadScene(openingSceneName);
        else
        {
            isStarting = false;
            if (startButton != null) startButton.interactable = true;
            Debug.LogError($"타이틀 다음 씬 '{openingSceneName}'이 Build Settings에 없습니다.");
        }
    }
}
