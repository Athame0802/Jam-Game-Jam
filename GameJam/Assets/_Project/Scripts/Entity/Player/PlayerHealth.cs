using System.Collections;
using UnityEngine;

/// <summary>
/// 플레이어 체력, 피격 색상, 피격 후 무적 시간과 사망 처리를 관리합니다.
/// </summary>
public sealed class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private int health = 100;

    [Header("Damage")]
    [SerializeField, Min(0f)] private float invincibilityTime = 1f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private DamageVignetteUI damageVignette;

    [Header("Death")]
    [SerializeField] private DeathScreenUI deathScreen;

    private float invincibleUntil;
    private Color originalColor;
    private bool isDead;

    public int MaxHealth => maxHealth;
    public bool IsInvincible => Time.time < invincibleUntil;
    public bool IsDead => isDead;

    public int Health
    {
        get => health;
        set => health = Mathf.Clamp(value, 0, maxHealth);
    }

    private void Awake()
    {
        Health = health;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (deathScreen == null)
            deathScreen = GetComponent<DeathScreenUI>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    /// <summary>
    /// 무적 상태가 아닐 때 피해를 받고 체력이 0이면 사망합니다.
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (isDead || IsInvincible || damage <= 0)
            return;

        // 화면에 피격 비네트를 표시합니다.
        damageVignette?.Play();

        DamagePopup.Show(
            transform.position,
            damage,
            new Color(1f, 0.3f, 0.3f, 1f)
        );

        Health -= damage;

        if (Health <= 0)
        {
            Die();
            return;
        }

        GrantInvincibility(invincibilityTime);
        StartCoroutine(DamageRoutine());
    }

    /// <summary>
    /// 무적 상태와 관계없이 즉시 사망시킵니다.
    /// 낙사 판정에서 사용합니다.
    /// </summary>
    public void Kill()
    {
        if (isDead)
            return;

        Health = 0;
        Die();
    }

    /// <summary>
    /// 지정한 시간 동안 플레이어에게 무적 상태를 부여합니다.
    /// </summary>
    public void GrantInvincibility(float duration)
    {
        if (isDead || duration <= 0f)
            return;

        invincibleUntil = Mathf.Max(
            invincibleUntil,
            Time.time + duration
        );
    }

    /// <summary>
    /// 최대 체력을 넘지 않는 범위에서 체력을 회복합니다.
    /// </summary>
    public void Heal(int amount)
    {
        if (isDead)
            return;

        Health += Mathf.Max(0, amount);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        StopAllCoroutines();

        SoundManager.TryPlay(Sound.PlayerDeath);

        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(false);

        Rigidbody2D body = GetComponent<Rigidbody2D>();

        if (body != null)
        {
            body.velocity = Vector2.zero;
            body.simulated = false;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color =
                new Color(0.42f, 0.64f, 0.78f, 0.7f);
        }

        if (deathScreen != null)
        {
            deathScreen.Show();
            return;
        }

        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(true);

        if (GameManager.Instance != null)
            GameManager.Instance.GoToLobby();
    }

    private IEnumerator DamageRoutine()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(invincibilityTime);

        if (spriteRenderer != null && !isDead)
            spriteRenderer.color = originalColor;
    }
}