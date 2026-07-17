using UnityEngine;

/// <summary>
/// PlayerAttack의 공격 실행 이벤트를 감지해 효과음을 재생합니다.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public sealed class PlayerAttackSFX : MonoBehaviour
{
    [Header("Attack Component")]
    [Tooltip("감지할 PlayerAttack입니다. 같은 오브젝트에 있으면 자동으로 찾습니다.")]
    [SerializeField] private PlayerAttack playerAttack;

    [Header("Attack SFX")]
    [Tooltip("공격할 때 재생할 효과음입니다.")]
    [SerializeField] private AudioClip attackClip;

    [SerializeField, Range(0f, 1f)]
    private float volume = 1f;

    [Header("Audio Source")]
    [Tooltip("효과음을 출력할 AudioSource입니다. 비워두면 자동으로 찾습니다.")]
    [SerializeField] private AudioSource audioSource;

    private void Awake()
    {
        if (playerAttack == null)
            playerAttack = GetComponent<PlayerAttack>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // 효과음 재생용 기본 설정
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnEnable()
    {
        if (playerAttack == null)
        {
            Debug.LogWarning(
                $"{name}: PlayerAttack이 연결되지 않았습니다.",
                this
            );

            return;
        }

        playerAttack.AttackPerformed += PlayAttackSound;
    }

    private void OnDisable()
    {
        if (playerAttack != null)
            playerAttack.AttackPerformed -= PlayAttackSound;
    }

    private void PlayAttackSound()
    {
        if (attackClip == null)
        {
            Debug.LogWarning(
                $"{name}: Attack Clip이 지정되지 않았습니다.",
                this
            );

            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning(
                $"{name}: AudioSource가 없습니다.",
                this
            );

            return;
        }

        audioSource.PlayOneShot(
            attackClip,
            volume
        );
    }
}