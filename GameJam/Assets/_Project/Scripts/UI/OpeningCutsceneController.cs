using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>게임 시작 시 상황 설명용 이미지 컷씬을 순서대로 재생합니다.</summary>
public sealed class OpeningCutsceneController : MonoBehaviour
{
    [System.Serializable]
#pragma warning disable CS0649 // Unity 직렬화로 씬에서 값이 할당됩니다.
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
    [SerializeField] private string nextSceneName = "StreetMarket";

    private bool advanceRequested;
    private bool isFinishing;
    private float acceptInputAfter;

    private void Start()
    {
        if (slides == null || slides.Length == 0)
        {
            FinishCutscene();
            return;
        }

        if (inputHintText != null)
            inputHintText.text = "SPACE / 클릭  다음     ESC  건너뛰기";
        StartCoroutine(PlayCutscene());
    }

    private void Update()
    {
        if (isFinishing) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            FinishCutscene();
            return;
        }

        if (Time.unscaledTime < acceptInputAfter) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
            advanceRequested = true;
    }

    private IEnumerator PlayCutscene()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            Slide slide = slides[i];
            advanceRequested = false;
            acceptInputAfter = Time.unscaledTime + 0.25f;

            if (sceneImage != null) sceneImage.sprite = slide.image;
            if (subtitleText != null) subtitleText.text = slide.subtitle;
            if (slideGroup != null) slideGroup.alpha = 0f;

            RectTransform imageRect = sceneImage != null ? sceneImage.rectTransform : null;
            if (imageRect != null) imageRect.localScale = Vector3.one * startZoom;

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

        FinishCutscene();
    }

    private IEnumerator Fade(float from, float to)
    {
        if (slideGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            slideGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }
        slideGroup.alpha = to;
    }

    private void FinishCutscene()
    {
        if (isFinishing) return;
        isFinishing = true;
        StopAllCoroutines();

        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogError($"컷씬 다음 씬 '{nextSceneName}'이 Build Settings에 없습니다.");
    }
}
