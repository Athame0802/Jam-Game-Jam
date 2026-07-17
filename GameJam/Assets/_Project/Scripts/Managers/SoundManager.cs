using UnityEngine;

public enum Sound
{
    PlayerAttack,
    PlayerHit,
    EnemyHit,
    EnemyDie,
    Purchase,
    Button
}

public sealed class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] clips;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void Play(Sound sound) => Play((int)sound);

    private void Play(int index)
    {
        if (audioSource == null || index < 0 || index >= clips.Length || clips[index] == null)
        {
            Debug.LogWarning($"Sound 인덱스 {index}에 재생 가능한 클립이 없습니다.");
            return;
        }

        audioSource.PlayOneShot(clips[index]);
    }
}
