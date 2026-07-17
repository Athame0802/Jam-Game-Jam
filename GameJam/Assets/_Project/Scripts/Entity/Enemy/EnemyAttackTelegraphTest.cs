using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public sealed class EnemyAttackTelegraphTest : MonoBehaviour, IDamageableWithPopup
{
    [Header("Attack Settings")]
    [SerializeField, Min(1)] private int health = 30;
    [SerializeField, Min(0)] private int damage = 10;
    [SerializeField, Min(0f)] private float preAttackDelay = .6f;
    [SerializeField, Min(0f)] private float attackCooldown = 1.2f;
    [SerializeField] private Transform attackPosition;
    [SerializeField] private Vector2 attackRange = new Vector2(1.5f, 1.2f);
    [SerializeField] private LayerMask playerLayer;

    [Header("Attack Warning")]
    [SerializeField] private Color warningColor = Color.red;
    [SerializeField] private bool attackAutomatically = true;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isAttacking;

    public bool IsEvadeWindowOpen { get; private set; }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    private void FixedUpdate()
    {
        if (!attackAutomatically || isAttacking) return;

        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        if (Physics2D.OverlapBox(center, attackRange, 0f, playerLayer) != null)
            Attack();
    }

    public void Attack()
    {
        if (isAttacking) return;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        IsEvadeWindowOpen = true;
        spriteRenderer.color = warningColor;

        yield return new WaitForSeconds(preAttackDelay);

        IsEvadeWindowOpen = false;
        spriteRenderer.color = originalColor;
        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        Collider2D hit = Physics2D.OverlapBox(center, attackRange, 0f, playerLayer);
        if (hit != null)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            target?.TakeDamage(damage);
        }

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    public bool TryEvade()
    {
        if (!IsEvadeWindowOpen) return false;

        IsEvadeWindowOpen = false;
        spriteRenderer.color = originalColor;
        return true;
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, DamagePopupType.Normal);
    }

    public void TakeDamage(int amount, DamagePopupType popupType)
    {
        if (amount <= 0) return;

        DamagePopup.Show(transform.position, amount, popupType);
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        IsEvadeWindowOpen = false;
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = attackPosition != null ? attackPosition.position : transform.position;
        Gizmos.DrawWireCube(center, attackRange);
    }
}
