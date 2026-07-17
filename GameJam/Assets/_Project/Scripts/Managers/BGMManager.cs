using System.Collections;
using UnityEngine;

/// <summary>
/// 씬이 바뀌어도 유지되며 BGM을 반복 재생하고 부드럽게 교체하는 싱글톤입니다.
/// 각 씬에 이 컴포넌트를 배치하면 새 씬의 설정을 기존 인스턴스가 이어받습니다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool loop = true;
    [SerializeField] private bool restartIfSameClip;

    [Header("Volume / Fade")]
    [SerializeField, Range(0f, 1f)] private float volume = .45f;
    [SerializeField, Min(0f)] private float fadeOutDuration = .35f;
    [SerializeField, Min(0f)] private float fadeInDuration = .65f;

    private AudioSource audioSource;
    private Coroutine transitionRoutine;

    public AudioClip CurrentClip => audioSource != null ? audioSource.clip : null;
    public bool IsPlaying => audioSource != null && audioSource.isPlaying;
    public float Volume => volume;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        ConfigureAudioSource();

        if (Instance != null && Instance != this)
        {
            Instance.ApplySceneSettings(this);

            if (playOnStart && bgmClip != null)
                Instance.Play(bgmClip, restartIfSameClip);

            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (Instance == this && playOnStart)
            PlaySelected();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>인스펙터의 BGM Clip에 등록한 곡을 재생합니다.</summary>
    public void PlaySelected()
    {
        if (bgmClip == null)
        {
            Debug.LogWarning("BGM Clip이 지정되지 않았습니다.", this);
            return;
        }

        Play(bgmClip, restartIfSameClip);
    }

    /// <summary>지정한 곡을 페이드 전환하여 재생합니다.</summary>
    public void Play(AudioClip clip) => Play(clip, false);

    public void Play(AudioClip clip, bool restartIfSame)
    {
        if (clip == null)
        {
            Debug.LogWarning("재생할 BGM AudioClip이 없습니다.", this);
            return;
        }

        bgmClip = clip;
        BeginTransition(PlayRoutine(clip, restartIfSame));
    }

    /// <summary>현재 BGM을 페이드 아웃한 뒤 정지합니다.</summary>
    public void Stop()
    {
        if (audioSource == null || (!audioSource.isPlaying && audioSource.clip == null))
            return;

        BeginTransition(StopRoutine());
    }

    public void Pause()
    {
        if (audioSource != null)
            audioSource.Pause();
    }

    public void Resume()
    {
        if (audioSource == null) return;

        if (audioSource.clip != null)
            audioSource.UnPause();
        else
            PlaySelected();
    }

    /// <summary>0~1 범위로 BGM 목표 음량을 변경합니다.</summary>
    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);

        if (transitionRoutine == null && audioSource != null)
            audioSource.volume = volume;
    }

    private void ApplySceneSettings(BGMManager sceneManager)
    {
        loop = sceneManager.loop;
        volume = sceneManager.volume;
        fadeOutDuration = sceneManager.fadeOutDuration;
        fadeInDuration = sceneManager.fadeInDuration;

        if (audioSource != null)
            audioSource.loop = loop;
    }

    private void ConfigureAudioSource()
    {
        audioSource.playOnAwake = false;
        audioSource.loop = loop;
        audioSource.spatialBlend = 0f;
        audioSource.dopplerLevel = 0f;
        audioSource.volume = volume;
    }

    private void BeginTransition(IEnumerator routine)
    {
        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        transitionRoutine = StartCoroutine(routine);
    }

    private IEnumerator PlayRoutine(AudioClip clip, bool restartIfSame)
    {
        bool sameClip = audioSource.clip == clip;
        if (sameClip && audioSource.isPlaying && !restartIfSame)
        {
            audioSource.loop = loop;
            yield return FadeVolume(audioSource.volume, volume, fadeInDuration);
            transitionRoutine = null;
            yield break;
        }

        if (audioSource.isPlaying)
            yield return FadeVolume(audioSource.volume, 0f, fadeOutDuration);

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = loop;
        audioSource.volume = fadeInDuration > 0f ? 0f : volume;
        audioSource.Play();

        if (fadeInDuration > 0f)
            yield return FadeVolume(0f, volume, fadeInDuration);

        transitionRoutine = null;
    }

    private IEnumerator StopRoutine()
    {
        if (audioSource.isPlaying)
            yield return FadeVolume(audioSource.volume, 0f, fadeOutDuration);

        audioSource.Stop();
        audioSource.clip = null;
        audioSource.volume = volume;
        transitionRoutine = null;
    }

    private IEnumerator FadeVolume(float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            audioSource.volume = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        audioSource.volume = to;
    }
}
