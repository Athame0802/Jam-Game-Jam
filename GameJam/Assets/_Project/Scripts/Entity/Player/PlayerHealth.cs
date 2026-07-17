using System.Collections;
using UnityEngine;

/// <summary>플레이어 체력, 피격 색상, 피격 후 무적 시간과 사망 시 외궁 귀환을 관리합니다.</summary>
public sealed class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private int health = 100;
    [SerializeField, Min(0f)] private float invincibilityTime = 1f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool isInvincible;
    private Color originalColor;

    public int MaxHealth => maxHealth;
    public int Health
    {
        get => health;
        set => health = Mathf.Clamp(value, 0, maxHealth);
    }

    private void Awake()
    {
        Health = health;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    /// <summary>무적 상태가 아닐 때 피해를 받고 체력이 0이면 외궁으로 이동합니다.</summary>
    public void TakeDamage(int damage)
    {
        if (isInvincible || damage <= 0) return;
        Health -= damage;
        StartCoroutine(DamageRoutine());
        if (Health <= 0 && GameManager.Instance != null) GameManager.Instance.GoToLobby();
    }

    /// <summary>최대 체력을 넘지 않는 범위에서 체력을 회복합니다.</summary>
    public void Heal(int amount) => Health += Mathf.Max(0, amount);

    private IEnumerator DamageRoutine()
    {
        isInvincible = true;
        if (spriteRenderer != null) spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(invincibilityTime);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        isInvincible = false;
    }
}
