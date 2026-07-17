using UnityEngine;

/// <summary>인스펙터의 AudioClip 배열과 동일한 인덱스로 사용할 효과음 목록입니다.</summary>
public enum Sound
{
    PlayerAttack,
    PlayerHit,
    EnemyHit,
    EnemyDie,
    Purchase,
    Button
}

/// <summary>Sound enum을 배열 인덱스로 변환하여 등록된 효과음을 재생하는 싱글톤입니다.</summary>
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

    /// <summary>선택한 효과음을 AudioSource를 통해 한 번 재생합니다.</summary>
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
