using UnityEngine;
using UnityEngine.Rendering.Universal;

public sealed class DokkebiFireVFX : MonoBehaviour
{
    [Header("Custom VFX Prefab (Optional)")]
    [Tooltip("지정하면 기본 효과 대신 이 프리팹을 지속적으로 재생합니다.")]
    [SerializeField] private GameObject effectPrefab;
    [SerializeField] private Transform effectParent;
    [SerializeField] private Vector3 localPosition;

    [Header("Default Blue Glow")]
    [SerializeField] private Color glowColor = new(0.05f, 0.45f, 1f, 1f);
    [SerializeField, Min(0f)] private float glowIntensity = 1.8f;
    [SerializeField, Min(0f)] private float glowRadius = 2f;

    [Header("Default Particle")]
    [SerializeField, Min(1)] private int particlesPerSecond = 18;
    [SerializeField] private Vector2 particleLifetime = new(.4f, .9f);
    [SerializeField] private Vector2 particleSize = new(.04f, .12f);
    [SerializeField] private Vector2 particleSpeed = new(.15f, .65f);

    private GameObject effectInstance;
    private Light2D defaultLight;
    private ParticleSystem defaultParticles;

    public void SetActive(bool active)
    {
        EnsureEffect();

        if (effectInstance != null)
            effectInstance.SetActive(active);

        if (defaultLight != null)
            defaultLight.enabled = active;

        if (defaultParticles != null)
        {
            if (active && !defaultParticles.isPlaying)
                defaultParticles.Play(true);
            else if (!active)
                defaultParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (effectInstance == null)
            return;

        foreach (ParticleSystem particle in effectInstance.GetComponentsInChildren<ParticleSystem>(true))
        {
            if (active)
                particle.Play(true);
            else
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void EnsureEffect()
    {
        Transform parent = effectParent != null ? effectParent : transform;

        if (effectPrefab != null)
        {
            if (effectInstance == null)
            {
                effectInstance = Instantiate(effectPrefab, parent);
                effectInstance.transform.localPosition = localPosition;
                effectInstance.transform.localRotation = Quaternion.identity;
            }
            return;
        }

        if (defaultLight == null)
        {
            GameObject lightObject = new("DokkebiFire_BlueGlow");
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.localPosition = localPosition;
            defaultLight = lightObject.AddComponent<Light2D>();
            defaultLight.lightType = Light2D.LightType.Point;
            defaultLight.color = glowColor;
            defaultLight.intensity = glowIntensity;
            defaultLight.pointLightInnerRadius = glowRadius * .25f;
            defaultLight.pointLightOuterRadius = glowRadius;
        }

        if (defaultParticles == null)
        {
            GameObject particleObject = new("DokkebiFire_BlueParticles");
            particleObject.transform.SetParent(parent, false);
            particleObject.transform.localPosition = localPosition;
            defaultParticles = particleObject.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = defaultParticles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startColor = glowColor;
            main.startLifetime = new ParticleSystem.MinMaxCurve(particleLifetime.x, particleLifetime.y);
            main.startSize = new ParticleSystem.MinMaxCurve(particleSize.x, particleSize.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(particleSpeed.x, particleSpeed.y);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = defaultParticles.emission;
            emission.rateOverTime = particlesPerSecond;

            ParticleSystem.ShapeModule shape = defaultParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = .35f;
        }
    }
}
