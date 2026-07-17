using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>활성 씬의 PlayerHealth를 찾아 현재 체력을 Slider에 표시합니다.</summary>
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
        BindToCurrentPlayer(true);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        BindToCurrentPlayer(true);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void LateUpdate()
    {
        // 씬을 이동하면 이전 씬의 PlayerHealth 참조는 파괴됩니다.
        if (playerHealth == null)
            BindToCurrentPlayer(true);

        Refresh(false);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerHealth = null;
        BindToCurrentPlayer(true);
    }

    private void ConfigureSlider()
    {
        if (healthSlider == null) return;

        healthSlider.minValue = 0f;
        healthSlider.wholeNumbers = true;
        healthSlider.interactable = false;
    }

    private void BindToCurrentPlayer(bool forceRefresh)
    {
        PlayerHealth nextPlayerHealth = FindCurrentPlayerHealth();
        if (playerHealth != nextPlayerHealth)
        {
            playerHealth = nextPlayerHealth;
            displayedHealth = -1;
            displayedMaxHealth = -1;
        }

        if (playerHealth == null)
        {
            ShowEmptyState();
            return;
        }

        if (forceRefresh)
            Refresh(true);
    }

    private static PlayerHealth FindCurrentPlayerHealth()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        PlayerHealth[] candidates = FindObjectsOfType<PlayerHealth>();

        for (int i = 0; i < candidates.Length; i++)
        {
            PlayerHealth candidate = candidates[i];
            if (candidate.gameObject.scene == activeScene)
                return candidate;
        }

        return candidates.Length > 0 ? candidates[0] : null;
    }

    private void ShowEmptyState()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = 1f;
            healthSlider.SetValueWithoutNotify(0f);
        }

        if (healthValueText != null)
            healthValueText.text = "- / -";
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
