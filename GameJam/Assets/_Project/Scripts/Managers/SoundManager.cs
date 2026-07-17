using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>게임에서 재생할 효과음의 종류입니다.</summary>
public enum Sound
{
    PlayerAttack = 0,
    PlayerJump = 1,
    PlayerDoubleJump = 2,
    PlayerLand = 3,
    PlayerEvade = 4,
    PlayerDash = 5,
    PlayerHeadbutt = 6,
    PlayerDeath = 7,
    WeakBlockBreak = 8,
    Purchase = 9,
    ShopOpen = 10,
    Count = 11
}

/// <summary>
/// 어느 씬에서 시작해도 자동으로 생성되어 효과음을 재생하는 싱글톤입니다.
/// Resources/DefaultSoundLibrary의 클립을 Sound enum 인덱스로 사용합니다.
/// </summary>
[DefaultExecutionOrder(-1000)]
[RequireComponent(typeof(AudioSource), typeof(AudioListener))]
public sealed class SoundManager : MonoBehaviour
{
    private const string DefaultLibraryPath = "DefaultSoundLibrary";

    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private SoundLibrary soundLibrary;
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        GameObject managerObject = new GameObject(nameof(SoundManager));
        managerObject.AddComponent<AudioSource>();
        managerObject.AddComponent<AudioListener>();
        managerObject.AddComponent<SoundManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (Application.isPlaying)
            DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        if (audioListener == null)
            audioListener = GetComponent<AudioListener>();
        if (audioListener == null)
            audioListener = gameObject.AddComponent<AudioListener>();
        if (soundLibrary == null)
            soundLibrary = Resources.Load<SoundLibrary>(DefaultLibraryPath);

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.dopplerLevel = 0f;

        SceneManager.sceneLoaded += HandleSceneLoaded;
        RefreshAudioListener();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (Instance == this)
            Instance = null;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshAudioListener();
    }

    /// <summary>
    /// 현재 씬에 별도 AudioListener가 있으면 그것을 사용하고,
    /// 없다면 SoundManager의 영구 AudioListener를 활성화합니다.
    /// </summary>
    private void RefreshAudioListener()
    {
        if (audioListener == null) return;

        AudioListener[] listeners = FindObjectsOfType<AudioListener>(true);
        bool hasOtherEnabledListener = false;
        for (int i = 0; i < listeners.Length; i++)
        {
            AudioListener listener = listeners[i];
            if (listener == audioListener)
                continue;

            if (listener.enabled && listener.gameObject.activeInHierarchy)
            {
                hasOtherEnabledListener = true;
                break;
            }
        }

        audioListener.enabled = !hasOtherEnabledListener;
    }

    /// <summary>SoundManager가 준비되어 있으면 지정한 효과음을 한 번 재생합니다.</summary>
    public static bool TryPlay(Sound sound, float volumeScale = 1f)
    {
        return Instance != null && Instance.Play(sound, volumeScale);
    }

    public bool Play(Sound sound, float volumeScale = 1f)
    {
        if (audioSource == null || soundLibrary == null)
            return false;

        AudioClip clip = soundLibrary.GetClip(sound);
        if (clip == null)
            return false;

        audioSource.PlayOneShot(
            clip,
            Mathf.Clamp01(volumeScale) * masterVolume
        );
        return true;
    }
}
