using UnityEngine;
using UnityEngine.UI;

/// <summary>PlayerHealth의 현재 체력을 UI Slider에 표시합니다.</summary>
[RequireComponent(typeof(Slider))]
public sealed class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Text healthValueText;

    private int displayedHealth = -1;
    private int displayedMaxHealth = -1;

    private void Awake()
    {
        if (healthSlider == null) healthSlider = GetComponent<Slider>();
        if (healthValueText == null)
            healthValueText = transform.Find("HealthValueText")?.GetComponent<Text>();
        ConfigureSlider();
        Refresh(true);
    }

    private void OnEnable() => Refresh(true);

    private void LateUpdate() => Refresh(false);

    private void ConfigureSlider()
    {
        if (healthSlider == null) return;

        healthSlider.minValue = 0f;
        healthSlider.wholeNumbers = true;
        healthSlider.interactable = false;
    }

    private void Refresh(bool force)
    {
        if (healthSlider == null || playerHealth == null) return;

        int maxHealth = playerHealth.MaxHealth;
        int health = playerHealth.Health;
        if (!force && displayedHealth == health && displayedMaxHealth == maxHealth) return;

        healthSlider.maxValue = maxHealth;
        healthSlider.SetValueWithoutNotify(health);
        if (healthValueText != null)
            healthValueText.text = $"{health} / {maxHealth}";

        displayedHealth = health;
        displayedMaxHealth = maxHealth;
    }
}
