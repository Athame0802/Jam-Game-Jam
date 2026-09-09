using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public abstract class EnemyAttackTelegraphTest : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField, Min(0)] protected int damage = 10;
    [SerializeField, Min(0f)] protected float preAttackDelay = .6f;
    [SerializeField, Min(0f)] protected float attackCooldown = 1.2f;
    [SerializeField] protected Transform attackPosition;
    [SerializeField] protected Vector2 attackRange = new Vector2(1.5f, 1.2f);
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected Animator animator = default;
    [SerializeField] private Transform attackDetectPosition;
    [SerializeField] private Vector2 attackDetectRange = new Vector2(1.5f, 1.2f);


    [Header("Attack Warning")]
    [SerializeField] protected bool attackAutomatically = true;

    public bool isAttacking { get; protected set; }

    public bool IsEvadeWindowOpen { get; protected set; }

    protected virtual void Awake()
    {
        ResolveAttackReferences();
    }

    /// <summary>
    /// 병합이나 프리팹 복제 과정에서 공격 참조가 비어 있어도 현재 적 오브젝트를 기준으로 복구합니다.
    /// </summary>
    protected void ResolveAttackReferences()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (attackDetectPosition == null)
            attackDetectPosition = attackPosition;

        if (playerLayer.value == 0)
        {
            int playerLayerIndex = LayerMask.NameToLayer("Player");
            if (playerLayerIndex >= 0)
                playerLayer = 1 << playerLayerIndex;
        }
    }

    private void FixedUpdate()
    {
        if (!attackAutomatically || isAttacking) return;

        ResolveAttackReferences();
        if (playerLayer.value == 0) return;

        Vector2 center = attackDetectPosition != null ? attackDetectPosition.position : transform.position;
        if (Physics2D.OverlapBox(center, attackDetectRange, 0f, playerLayer) != null)
            Attack();
    }

    public void Attack()
    {
        if (isAttacking) return;
        ResolveAttackReferences();
        StartCoroutine(AttackRoutine());
    }

    protected virtual IEnumerator AttackRoutine()
    {
        isAttacking = true;
        IsEvadeWindowOpen = true;
        animator?.SetTrigger("PreAttack");

        yield return new WaitForSeconds(preAttackDelay);
        animator?.SetTrigger("Attack");

        IsEvadeWindowOpen = false;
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
        return true;
    }

    protected virtual void OnDisable()
    {
        IsEvadeWindowOpen = false;
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = attackPosition != null ? attackPosition.position : transform.position;
        Gizmos.DrawWireCube(center, attackRange);

        Gizmos.color = Color.cyan;
        Vector3 center2 = attackDetectPosition != null ? attackDetectPosition.position : transform.position;
        Gizmos.DrawWireCube(center2, attackDetectRange);
    }
}
