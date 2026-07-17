using System.Collections;
using UnityEngine;

/// <summary>플레이어 체력, 피격 색상, 피격 후 무적 시간과 사망 시 외궁 귀환을 관리합니다.</summary>
public sealed class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private int health = 100;
    [SerializeField, Min(0f)] private float invincibilityTime = 1f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private float invincibleUntil;
    private Color originalColor;

    public int MaxHealth => maxHealth;
    public bool IsInvincible => Time.time < invincibleUntil;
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
        if (IsInvincible || damage <= 0) return;
        DamagePopup.Show(transform.position, damage, new Color(1f, .3f, .3f, 1f));
        Health -= damage;
        GrantInvincibility(invincibilityTime);
        StartCoroutine(DamageRoutine());
        if (Health <= 0 && GameManager.Instance != null) GameManager.Instance.GoToLobby();
    }

    public void GrantInvincibility(float duration)
    {
        if (duration <= 0f) return;
        invincibleUntil = Mathf.Max(invincibleUntil, Time.time + duration);
    }

    /// <summary>최대 체력을 넘지 않는 범위에서 체력을 회복합니다.</summary>
    public void Heal(int amount) => Health += Mathf.Max(0, amount);

    private IEnumerator DamageRoutine()
    {
        if (spriteRenderer != null) spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(invincibilityTime);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }
}
