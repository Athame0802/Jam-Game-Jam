using System.Collections;
using UnityEngine;

/// <summary>
/// PlayerAttack의 공격 실행 이벤트를 감지해
/// 효과음, 무기 글로우, 파티클 효과를 재생합니다.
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

    [Header("Weapon Glow")]
    [Tooltip("글로우 효과를 적용할 무기 Renderer입니다.")]
    [SerializeField] private Renderer weaponRenderer;

    [Tooltip("머티리얼에서 사용하는 Emission 프로퍼티 이름입니다.")]
    [SerializeField] private string emissionProperty = "_EmissionColor";

    [Tooltip("글로우 색상입니다.")]
    [SerializeField, ColorUsage(true, true)]
    private Color glowColor = new Color(1f, 0.2f, 0.05f, 1f);

    [Tooltip("글로우 최대 밝기입니다.")]
    [SerializeField, Min(0f)]
    private float glowIntensity = 4f;

    [Header("Particle")]
    [Tooltip("무기에서 재생할 파티클입니다.")]
    [SerializeField] private ParticleSystem weaponParticle;

    [Header("Effect Timing")]
    [SerializeField, Min(0f)]
    private float fadeInDuration = 0.1f;

    [SerializeField, Min(0f)]
    private float activeDuration = 0.5f;

    [SerializeField, Min(0f)]
    private float fadeOutDuration = 0.3f;

    private MaterialPropertyBlock propertyBlock;
    private Coroutine effectCoroutine;
    private int emissionPropertyId;

    private void Awake()
    {
        if (playerAttack == null)
            playerAttack = GetComponent<PlayerAttack>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        propertyBlock = new MaterialPropertyBlock();
        emissionPropertyId = Shader.PropertyToID(emissionProperty);

        SetGlow(0f);

        if (weaponParticle != null)
        {
            weaponParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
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

        playerAttack.AttackPerformed += PlayAttackEffect;
    }

    private void OnDisable()
    {
        if (playerAttack != null)
            playerAttack.AttackPerformed -= PlayAttackEffect;

        StopEffectImmediately();
    }

    private void PlayAttackEffect()
    {
        PlaySound();

        // 연속 발동하면 이전 연출을 중단하고 처음부터 다시 시작합니다.
        if (effectCoroutine != null)
            StopCoroutine(effectCoroutine);

        effectCoroutine = StartCoroutine(PlayVisualEffect());
    }

    private void PlaySound()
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

        audioSource.PlayOneShot(attackClip, volume);
    }

    private IEnumerator PlayVisualEffect()
    {
        if (weaponParticle != null)
        {
            weaponParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            weaponParticle.Play(true);
        }

        // 글로우가 켜짐
        yield return FadeGlow(
            0f,
            glowIntensity,
            fadeInDuration
        );

        // 일정 시간 유지
        if (activeDuration > 0f)
            yield return new WaitForSeconds(activeDuration);

        // 새 파티클 생성을 중단하고 기존 입자는 자연스럽게 사라지게 함
        if (weaponParticle != null)
        {
            weaponParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        // 글로우가 사라짐
        yield return FadeGlow(
            glowIntensity,
            0f,
            fadeOutDuration
        );

        effectCoroutine = null;
    }

    private IEnumerator FadeGlow(
        float startIntensity,
        float endIntensity,
        float duration)
    {
        if (duration <= 0f)
        {
            SetGlow(endIntensity);
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float intensity = Mathf.Lerp(
                startIntensity,
                endIntensity,
                progress
            );

            SetGlow(intensity);

            yield return null;
        }

        SetGlow(endIntensity);
    }

    private void SetGlow(float intensity)
    {
        if (weaponRenderer == null || propertyBlock == null)
            return;

        weaponRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor(
            emissionPropertyId,
            glowColor * intensity
        );

        weaponRenderer.SetPropertyBlock(propertyBlock);
    }

    private void StopEffectImmediately()
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }

        SetGlow(0f);

        if (weaponParticle != null)
        {
            weaponParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}
