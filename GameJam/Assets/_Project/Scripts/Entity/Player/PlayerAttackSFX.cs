using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

[RequireComponent(typeof(AudioSource))]
public sealed class PlayerAttackSFX : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private PlayerAttack playerAttack;

    [Header("SFX")]
    [FormerlySerializedAs("attackClip")]
    [SerializeField] private AudioClip dokkebiFireClip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private AudioSource audioSource;

    [Header("Optional Overrides")]
    [SerializeField] private Transform swordTip;
    [SerializeField] private ParticleSystem swordTipParticle;

    [Header("Glow")]
    [SerializeField] private Color glowColor = new(1f, .12f, .02f, 1f);
    [SerializeField, Min(0f)] private float characterGlowIntensity = 1.2f;
    [SerializeField, Min(0f)] private float swordTipGlowIntensity = 4f;
    [SerializeField, Min(0f)] private float characterGlowRadius = 1.7f;
    [SerializeField, Min(0f)] private float swordTipGlowRadius = 1.1f;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float fadeInDuration = .08f;
    [SerializeField, Min(0f)] private float activeDuration = .2f;
    [SerializeField, Min(0f)] private float fadeOutDuration = .3f;

    private Light2D characterLight;
    private Light2D swordTipLight;
    private Coroutine effectCoroutine;

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    private void OnEnable()
    {
        FindPlayerAttack();
        if (playerAttack == null)
        {
            Debug.LogWarning($"{name}: PlayerAttack을 찾지 못했습니다.", this);
            return;
        }

        playerAttack.AttackPerformed += OnAttackPerformed;
    }

    private void OnDisable()
    {
        if (playerAttack != null) playerAttack.AttackPerformed -= OnAttackPerformed;
        StopEffectImmediately();
    }

    private void FindPlayerAttack()
    {
        if (playerAttack == null) playerAttack = FindObjectOfType<PlayerAttack>();
    }

    private void OnAttackPerformed()
    {
        if (playerAttack != null && playerAttack.IsDokkebiFireActive)
            PlayDokkebiFireEffect();
    }

    public void PlayDokkebiFireEffect()
    {
        EnsureRuntimeEffects();
        if (dokkebiFireClip != null && audioSource != null)
            audioSource.PlayOneShot(dokkebiFireClip, volume);

        if (effectCoroutine != null) StopCoroutine(effectCoroutine);
        effectCoroutine = StartCoroutine(PlayEffect());
    }

    private void EnsureRuntimeEffects()
    {
        FindPlayerAttack();
        if (playerAttack == null) return;

        Transform playerTransform = playerAttack.transform;
        Transform tipTransform = swordTip != null ? swordTip : playerAttack.AttackEffectOrigin;

        if (characterLight == null)
            characterLight = CreatePointLight("DokkebiFire_CharacterGlow", playerTransform, characterGlowRadius);
        if (swordTipLight == null)
            swordTipLight = CreatePointLight("DokkebiFire_SwordTipGlow", tipTransform, swordTipGlowRadius);
        if (swordTipParticle == null)
            swordTipParticle = CreateParticleSystem(tipTransform);
    }

    private Light2D CreatePointLight(string objectName, Transform parent, float radius)
    {
        GameObject lightObject = new(objectName);
        lightObject.transform.SetParent(parent, false);
        Light2D newLight = lightObject.AddComponent<Light2D>();
        newLight.lightType = Light2D.LightType.Point;
        newLight.color = glowColor;
        newLight.intensity = 0f;
        newLight.pointLightInnerRadius = radius * .25f;
        newLight.pointLightOuterRadius = radius;
        return newLight;
    }

    private ParticleSystem CreateParticleSystem(Transform parent)
    {
        GameObject particleObject = new("DokkebiFire_SwordTipParticles");
        particleObject.transform.SetParent(parent, false);
        ParticleSystem particles = particleObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = .6f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.2f, .55f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.4f, 1.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(.05f, .16f);
        main.startColor = glowColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = .08f;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return particles;
    }

    private IEnumerator PlayEffect()
    {
        SetGlow(0f);
        if (swordTipParticle != null)
        {
            swordTipParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            swordTipParticle.Emit(24);
        }

        yield return FadeGlow(0f, 1f, fadeInDuration);
        if (activeDuration > 0f) yield return new WaitForSeconds(activeDuration);
        yield return FadeGlow(1f, 0f, fadeOutDuration);
        effectCoroutine = null;
    }

    private IEnumerator FadeGlow(float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            SetGlow(to);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetGlow(Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        SetGlow(to);
    }

    private void SetGlow(float amount)
    {
        if (characterLight != null) characterLight.intensity = characterGlowIntensity * amount;
        if (swordTipLight != null) swordTipLight.intensity = swordTipGlowIntensity * amount;
    }

    private void StopEffectImmediately()
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
            effectCoroutine = null;
        }
        SetGlow(0f);
        if (swordTipParticle != null)
            swordTipParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
