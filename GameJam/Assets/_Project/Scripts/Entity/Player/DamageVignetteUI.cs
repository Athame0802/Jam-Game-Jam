using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public sealed class DamageVignetteUI : MonoBehaviour
{
    [SerializeField] private Image vignetteImage;

    [Header("Vignette Settings")]
    [SerializeField, Min(0f)] private float holdDuration = 0.05f;
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.35f;
    [SerializeField, Range(0f, 1f)] private float maximumAlpha = 0.6f;
    [SerializeField] private Color vignetteColor = Color.red;
    [SerializeField] private bool useUnscaledTime = true;

    private Coroutine vignetteRoutine;

    private void Reset()
    {
        vignetteImage = GetComponent<Image>();

        if (vignetteImage != null)
        {
            vignetteImage.raycastTarget = false;
            SetAlpha(0f);
        }
    }

    private void Awake()
    {
        if (vignetteImage == null)
            vignetteImage = GetComponent<Image>();

        vignetteImage.raycastTarget = false;
        SetAlpha(0f);
    }

    private void OnEnable()
    {
        if (vignetteImage == null)
            vignetteImage = GetComponent<Image>();

        SetAlpha(0f);
    }

    private void OnDisable()
    {
        vignetteRoutine = null;

        if (vignetteImage != null)
            SetAlpha(0f);
    }

    public void Play()
    {
        if (!isActiveAndEnabled || vignetteImage == null)
            return;

        if (vignetteRoutine != null)
            StopCoroutine(vignetteRoutine);

        vignetteRoutine = StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        SetAlpha(maximumAlpha);

        float holdElapsed = 0f;

        while (holdElapsed < holdDuration)
        {
            holdElapsed += GetDeltaTime();
            yield return null;
        }

        float fadeElapsed = 0f;

        while (fadeElapsed < fadeDuration)
        {
            fadeElapsed += GetDeltaTime();

            float progress = Mathf.Clamp01(fadeElapsed / fadeDuration);
            float alpha = Mathf.Lerp(maximumAlpha, 0f, progress);

            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f);
        vignetteRoutine = null;
    }

    private float GetDeltaTime()
    {
        return useUnscaledTime
            ? Time.unscaledDeltaTime
            : Time.deltaTime;
    }

    private void SetAlpha(float alpha)
    {
        if (vignetteImage == null)
            return;

        Color color = vignetteColor;
        color.a = Mathf.Clamp01(alpha);
        vignetteImage.color = color;
    }
}