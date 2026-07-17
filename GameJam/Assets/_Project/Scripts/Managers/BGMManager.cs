using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BGMTrack
{
    Main = 0,
    Gameplay = 1,
    Boss = 2,
    Count = 3
}

/// <summary>
/// 씬 이름에 맞는 BGM을 반복 재생하고 곡이 바뀔 때 부드럽게 교체합니다.
/// 어느 씬에서 시작해도 자동으로 생성되어 유지됩니다.
/// </summary>
[DefaultExecutionOrder(-900)]
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class BGMManager : MonoBehaviour
{
    private const string DefaultLibraryPath = "DefaultBGMLibrary";

    public static BGMManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private BGMLibrary bgmLibrary;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool selectClipByScene = true;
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

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        GameObject managerObject = new GameObject(nameof(BGMManager));
        managerObject.AddComponent<AudioSource>();
        managerObject.AddComponent<BGMManager>();
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        ConfigureAudioSource();

        if (Instance != null && Instance != this)
        {
            Instance.ApplySceneSettings(this);
            if (!selectClipByScene && playOnStart && bgmClip != null)
                Instance.Play(bgmClip, restartIfSameClip);

            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        if (Application.isPlaying)
            DontDestroyOnLoad(gameObject);

        if (bgmLibrary == null)
            bgmLibrary = Resources.Load<BGMLibrary>(DefaultLibraryPath);

        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this || !playOnStart || audioSource.isPlaying)
            return;

        if (selectClipByScene)
            PlayForScene(SceneManager.GetActiveScene());
        else
            PlaySelected();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        Instance = null;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance == this && playOnStart && selectClipByScene)
            PlayForScene(scene);
    }

    private void PlayForScene(Scene scene)
    {
        if (bgmLibrary == null)
            return;

        BGMTrack track = GetTrackForScene(scene.name);
        AudioClip clip = bgmLibrary.GetClip(track);
        if (clip != null)
            Play(clip, restartIfSameClip);
    }

    private static BGMTrack GetTrackForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "Tutorial":
            case "PondGarden":
            case "BanquetHall":
            case "RoyalResidence":
                return BGMTrack.Gameplay;

            case "ThroneRoom":
                return BGMTrack.Boss;

            case "Title":
            case "OpeningCutscene":
            case "StreetMarket":
            case "Ending":
            default:
                return BGMTrack.Main;
        }
    }

    public void PlaySelected()
    {
        if (bgmClip != null)
            Play(bgmClip, restartIfSameClip);
    }

    public void Play(AudioClip clip) => Play(clip, false);

    public void Play(AudioClip clip, bool restartIfSame)
    {
        if (clip == null || audioSource == null)
            return;

        bgmClip = clip;
        BeginTransition(PlayRoutine(clip, restartIfSame));
    }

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
        else if (selectClipByScene)
            PlayForScene(SceneManager.GetActiveScene());
        else
            PlaySelected();
    }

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

        if (sceneManager.bgmLibrary != null)
            bgmLibrary = sceneManager.bgmLibrary;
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
