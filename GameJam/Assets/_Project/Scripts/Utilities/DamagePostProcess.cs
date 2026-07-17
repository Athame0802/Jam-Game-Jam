using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DamageVignetteByHealth : MonoBehaviour
{
    [Header("감시할 체력 스크립트")]
    [Tooltip("플레이어의 체력 또는 피격 스크립트를 넣으세요.")]
    [SerializeField] private MonoBehaviour healthScript;

    [Tooltip("현재 체력을 저장하는 변수 또는 프로퍼티 이름")]
    [SerializeField] private string currentHealthName = "currentHealth";

    [Tooltip("최대 체력 변수 또는 프로퍼티 이름. 찾지 못하면 아래 기본값을 사용합니다.")]
    [SerializeField] private string maximumHealthName = "maximumHealth";

    [SerializeField] private float fallbackMaximumHealth = 100f;

    [Header("Post-processing Volume")]
    [SerializeField] private Volume volume;

    [Header("비네트 설정")]
    [SerializeField] private Color damageColor = Color.red;

    [Range(0f, 1f)]
    [SerializeField] private float minimumIntensity = 0.25f;

    [Range(0f, 1f)]
    [SerializeField] private float maximumIntensity = 0.55f;

    [SerializeField] private float fadeDuration = 0.5f;

    private Vignette vignette;
    private MemberInfo currentHealthMember;
    private MemberInfo maximumHealthMember;

    private Coroutine fadeCoroutine;

    private float previousHealth;
    private float currentVignetteIntensity;
    private bool initialized;

    private void Start()
    {
        if (!SetupVolume())
            return;

        if (!SetupHealthReader())
            return;

        previousHealth = ReadNumber(
            currentHealthMember,
            fallbackMaximumHealth
        );

        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized || healthScript == null)
            return;

        float currentHealth = ReadNumber(
            currentHealthMember,
            previousHealth
        );

        // 이전 프레임보다 체력이 줄었다면 피격으로 판단
        if (currentHealth < previousHealth)
        {
            float damage = previousHealth - currentHealth;

            float maximumHealth = ReadNumber(
                maximumHealthMember,
                fallbackMaximumHealth
            );

            maximumHealth = Mathf.Max(maximumHealth, 1f);

            float strength = Mathf.Clamp01(
                damage / maximumHealth
            );

            // 작은 피해도 화면에서 확인할 수 있게 보정
            strength = Mathf.Max(strength, 0.25f);

            PlayDamageVignette(strength);
        }

        previousHealth = currentHealth;
    }

    private bool SetupVolume()
    {
        if (volume == null)
            volume = GetComponent<Volume>();

        if (volume == null)
        {
            Debug.LogError(
                "DamageVignetteByHealth: Volume이 연결되지 않았습니다.",
                this
            );

            enabled = false;
            return false;
        }

        if (volume.profile == null)
        {
            Debug.LogError(
                "DamageVignetteByHealth: Volume Profile이 없습니다.",
                this
            );

            enabled = false;
            return false;
        }

        if (!volume.profile.TryGet(out vignette))
        {
            Debug.LogError(
                "DamageVignetteByHealth: Volume Profile에 Vignette를 추가하세요.",
                this
            );

            enabled = false;
            return false;
        }

        vignette.active = true;

        vignette.color.overrideState = true;
        vignette.color.value = damageColor;

        vignette.intensity.overrideState = true;
        vignette.intensity.value = 0f;

        return true;
    }

    private bool SetupHealthReader()
    {
        if (healthScript == null)
        {
            Debug.LogError(
                "DamageVignetteByHealth: Health Script를 연결하세요.",
                this
            );

            enabled = false;
            return false;
        }

        System.Type scriptType = healthScript.GetType();

        currentHealthMember = FindNumericMember(
            scriptType,
            currentHealthName
        );

        maximumHealthMember = FindNumericMember(
            scriptType,
            maximumHealthName
        );

        if (currentHealthMember == null)
        {
            Debug.LogError(
                $"DamageVignetteByHealth: " +
                $"{scriptType.Name}에서 '{currentHealthName}' 변수를 찾지 못했습니다.",
                this
            );

            enabled = false;
            return false;
        }

        if (maximumHealthMember == null)
        {
            Debug.LogWarning(
                $"'{maximumHealthName}'을 찾지 못했습니다. " +
                $"기본 최대 체력 {fallbackMaximumHealth}을 사용합니다.",
                this
            );
        }

        return true;
    }

    private MemberInfo FindNumericMember(
        System.Type scriptType,
        string memberName
    )
    {
        const BindingFlags flags =
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic;

        FieldInfo field = scriptType.GetField(
            memberName,
            flags
        );

        if (field != null && IsNumeric(field.FieldType))
            return field;

        PropertyInfo property = scriptType.GetProperty(
            memberName,
            flags
        );

        if (property != null &&
            property.CanRead &&
            IsNumeric(property.PropertyType))
        {
            return property;
        }

        return null;
    }

    private bool IsNumeric(System.Type type)
    {
        return type == typeof(int) ||
               type == typeof(float) ||
               type == typeof(double) ||
               type == typeof(long) ||
               type == typeof(short);
    }

    private float ReadNumber(
        MemberInfo member,
        float fallback
    )
    {
        if (member == null || healthScript == null)
            return fallback;

        object value = null;

        if (member is FieldInfo field)
        {
            value = field.GetValue(healthScript);
        }
        else if (member is PropertyInfo property)
        {
            value = property.GetValue(healthScript);
        }

        if (value == null)
            return fallback;

        try
        {
            return System.Convert.ToSingle(value);
        }
        catch
        {
            return fallback;
        }
    }

    private void PlayDamageVignette(float strength)
    {
        float targetIntensity = Mathf.Lerp(
            minimumIntensity,
            maximumIntensity,
            Mathf.Clamp01(strength)
        );

        currentVignetteIntensity = Mathf.Max(
            currentVignetteIntensity,
            targetIntensity
        );

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(
            FadeVignetteOut()
        );
    }

    private IEnumerator FadeVignetteOut()
    {
        float startIntensity =
            currentVignetteIntensity;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / fadeDuration
            );

            float easedProgress =
                progress * progress;

            SetVignetteIntensity(
                Mathf.Lerp(
                    startIntensity,
                    0f,
                    easedProgress
                )
            );

            yield return null;
        }

        SetVignetteIntensity(0f);
        fadeCoroutine = null;
    }

    private void SetVignetteIntensity(float intensity)
    {
        currentVignetteIntensity = intensity;

        if (vignette != null)
            vignette.intensity.value = intensity;
    }
}