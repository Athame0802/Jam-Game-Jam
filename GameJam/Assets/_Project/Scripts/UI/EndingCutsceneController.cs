using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>엔딩 이미지를 순서대로 재생하고 마지막에 타이틀로 돌아갑니다.</summary>
public sealed class EndingCutsceneController : MonoBehaviour
{
    [System.Serializable]
#pragma warning disable CS0649 // Unity Inspector에서 직렬화된 값이 할당됩니다.
    private struct Slide
    {
        public Sprite image;
        [TextArea(2, 4)] public string subtitle;
        [Min(0.5f)] public float duration;
    }
#pragma warning restore CS0649

    [SerializeField] private Slide[] slides;
    [SerializeField] private Image sceneImage;
    [SerializeField] private CanvasGroup slideGroup;
    [SerializeField] private Text subtitleText;
    [SerializeField] private Text inputHintText;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.55f;
    [SerializeField, Min(1f)] private float startZoom = 1.035f;
    [SerializeField] private string titleSceneName = "Title";

    private bool advanceRequested;
    private bool isFinishing;
    private float acceptInputAfter;

    private void Start()
    {
        Time.timeScale = 1f;

        if (slides == null || slides.Length == 0)
        {
            ReturnToTitle();
            return;
        }

        if (inputHintText != null)
            inputHintText.text = "SPACE / 클릭  다음     ESC  건너뛰기";

        StartCoroutine(PlayCutscene());
    }

    private void Update()
    {
        if (isFinishing)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToTitle();
            return;
        }

        if (Time.unscaledTime < acceptInputAfter)
            return;

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetMouseButtonDown(0))
            advanceRequested = true;
    }

    private IEnumerator PlayCutscene()
    {
        foreach (Slide slide in slides)
        {
            advanceRequested = false;
            acceptInputAfter = Time.unscaledTime + 0.25f;

            if (sceneImage != null)
                sceneImage.sprite = slide.image;
            if (subtitleText != null)
                subtitleText.text = slide.subtitle;
            if (slideGroup != null)
                slideGroup.alpha = 0f;

            RectTransform imageRect = sceneImage != null ? sceneImage.rectTransform : null;
            if (imageRect != null)
                imageRect.localScale = Vector3.one * startZoom;

            yield return Fade(0f, 1f);

            float elapsed = 0f;
            float displayDuration = Mathf.Max(0.5f, slide.duration);
            while (!advanceRequested && elapsed < displayDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (imageRect != null)
                {
                    float progress = Mathf.Clamp01(elapsed / displayDuration);
                    imageRect.localScale = Vector3.one * Mathf.Lerp(startZoom, 1f, progress);
                }
                yield return null;
            }

            yield return Fade(1f, 0f);
        }

        ReturnToTitle();
    }

    private IEnumerator Fade(float from, float to)
    {
        if (slideGroup == null)
            yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            slideGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        slideGroup.alpha = to;
    }

    private void ReturnToTitle()
    {
        if (isFinishing)
            return;

        isFinishing = true;
        StopAllCoroutines();

        if (Application.CanStreamedLevelBeLoaded(titleSceneName))
            SceneManager.LoadScene(titleSceneName);
        else
            Debug.LogError($"엔딩 다음 씬 '{titleSceneName}'이 Build Settings에 없습니다.");
    }
}
