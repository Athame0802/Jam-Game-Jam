using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>
/// 적의 체력, 순찰, 플레이어 탐색 및 추적, 범위 공격, 피격, 사망 보상을 제공하는 기반 클래스입니다.
/// 실제 요괴는 이 클래스를 상속하여 고유 동작을 추가할 수 있습니다.
/// </summary>
public abstract class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int health = 30;
    [SerializeField] protected int damage = 10;
    [SerializeField] protected int soulPointReward = 10;
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected Transform attackPosition;
    [SerializeField] protected Vector2 attackRange = Vector2.one;
    [SerializeField] protected PlayerCurrent playerCurrent;
    [SerializeField] protected PlayerHealth playerHealth;
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected float detectionDistance = 6f;
    [SerializeField] protected LayerMask detectionMask;
    [SerializeField] protected SpriteRenderer spriteRenderer;

    protected Rigidbody2D Body { get; private set; }
    protected Transform Player { get; private set; }
    private bool isAttacking;
    private bool isDead;
    private int moveDirection = 1;
    private Color originalColor;
    private float initialScaleX;
    private int facingDirection = 1;

    protected virtual void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        // 적 루트의 원래 크기를 보존하면서 이동 방향에 따라 x축 부호만 변경합니다.
        initialScaleX = Mathf.Abs(transform.localScale.x);
        facingDirection = transform.localScale.x >= 0f ? 1 : -1;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
        if (playerHealth != null) Player = playerHealth.transform;
    }

    /// <summary>플레이어를 추적하거나 순찰하며 공격 범위에 들어오면 공격을 요청합니다.</summary>
    protected virtual void FixedUpdate()
    {
        if (isDead) return;
        FindPlayer();

        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        bool playerInAttackRange = Physics2D.OverlapBox(center, attackRange, 0f, playerLayer) != null;

        // 공격 준비 및 실행 중에는 수평 이동을 멈춰 플레이어를 지나치지 않게 합니다.
        if (isAttacking || playerInAttackRange)
        {
            Body.velocity = new Vector2(0f, Body.velocity.y);
            if (playerInAttackRange) Attack();
            return;
        }

        float direction = Player != null ? Mathf.Sign(Player.position.x - transform.position.x) : moveDirection;
        Body.velocity = new Vector2(direction * speed, Body.velocity.y);
        if (Mathf.Abs(direction) > .01f) SetFacingDirection(direction > 0f ? 1 : -1);
    }

    /// <summary>적 루트와 모든 자식 오브젝트가 이동 방향을 바라보도록 좌우 반전합니다.</summary>
    private void SetFacingDirection(int direction)
    {
        if (facingDirection == direction) return;

        facingDirection = direction;
        Vector3 scale = transform.localScale;
        scale.x = initialScaleX * facingDirection;
        transform.localScale = scale;
    }

    protected virtual void FindPlayer()
    {
        if (Player != null) return;
        RaycastHit2D right = Physics2D.Raycast(transform.position, Vector2.right, detectionDistance, detectionMask);
        RaycastHit2D left = Physics2D.Raycast(transform.position, Vector2.left, detectionDistance, detectionMask);
        Collider2D found = right.collider != null && right.collider.CompareTag("Player") ? right.collider : left.collider;
        if (found != null)
        {
            Player = found.transform;
            if (playerHealth == null) found.TryGetComponent(out playerHealth);
        }
    }

    /// <summary>중복 공격을 막고 공격 대기 시간이 포함된 코루틴을 시작합니다.</summary>
    public virtual void Attack()
    {
        if (isAttacking || isDead) return;
        StartCoroutine(AttackRoutine());
        Debug.Log("적의 공격");
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        yield return new WaitForSeconds(attackCooldown);
        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        Collider2D hit = Physics2D.OverlapBox(center, attackRange, 0f, playerLayer);
        if (hit != null && hit.TryGetComponent(out IDamageable target)) {
            target.TakeDamage(damage);
            Debug.Log("때림");
        }
        else
        {
            Debug.Log("못때림");
        }
        isAttacking = false;
    }

    /// <summary>체력을 감소시키고 짧게 붉게 표시하며 체력이 없으면 Die를 호출합니다.</summary>
    public virtual void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;
        health -= amount;
        if (spriteRenderer != null) StartCoroutine(HitFlash());
        if (health <= 0) Die();
    }

    private IEnumerator HitFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(.1f);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    /// <summary>영혼 포인트를 지급하고 부적 효과를 판정한 후 적 오브젝트를 제거합니다.</summary>
    public virtual void Die()
    {
        if (isDead) return;
        isDead = true;
        if (playerCurrent != null)
        {
            playerCurrent.SoulPoints += soulPointReward;
            if (playerCurrent.IsSkillActive(Skill.Amulet) && playerHealth != null && Random.value < .2f)
                playerHealth.Heal(Mathf.CeilToInt(playerHealth.MaxHealth * .05f));
        }
        Destroy(gameObject);
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (Player == null && !collision.collider.CompareTag("Player")) moveDirection *= -1;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPosition != null ? attackPosition.position : transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * detectionDistance);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * detectionDistance);
    }
}
