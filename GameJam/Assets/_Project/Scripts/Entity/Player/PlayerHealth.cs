using System.Collections;
using UnityEngine;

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

    public void TakeDamage(int damage)
    {
        if (isInvincible || damage <= 0) return;
        Health -= damage;
        StartCoroutine(DamageRoutine());
        if (Health <= 0 && GameManager.Instance != null) GameManager.Instance.GoToLobby();
    }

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
