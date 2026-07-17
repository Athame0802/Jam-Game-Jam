using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>
/// 적의 체력, 순찰, 플레이어 탐색 및 추적, 범위 공격, 피격, 사망 보상을 제공하는 기반 클래스입니다.
/// 실제 요괴는 이 클래스를 상속하여 고유 동작을 추가할 수 있습니다.
/// </summary>
public abstract class EnemyBase : MonoBehaviour, IDamageableWithPopup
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
    [SerializeField, Range(2, 16)] protected int detectionRayCount = 7;
    [SerializeField, Range(0f, 90f)] protected float detectionArcAngle = 90f;
    [SerializeField] protected SpriteRenderer spriteRenderer;

    [Header("순찰 낭떠러지 감지")]
    [Tooltip("지정하면 이 위치에서 아래로 바닥을 검사합니다. 비워두면 전방 거리를 이용합니다.")]
    [SerializeField] protected Transform groundAheadCheck;
    [SerializeField, Min(0f)] protected float groundCheckForwardDistance = .5f;
    [SerializeField, Min(0f)] protected float groundCheckDownDistance = 1f;
    [SerializeField] protected LayerMask groundLayer = 1 << 10; // 프로젝트의 기본 Ground 레이어
    [SerializeField, Min(0f)] protected float turnGroundCheckDelay = .2f;

    protected Rigidbody2D Body { get; private set; }
    protected Transform Player { get; private set; }
    public Vector2 LookDirection { get; private set; } = Vector2.right;
    private bool isAttacking;
    private bool isDead;
    private int moveDirection = 1;
    private Color originalColor;
    private float initialScaleX;
    private int facingDirection = 1;
    private Collider2D bodyCollider;
    private float nextGroundCheckTime;
    private EnemyAttackTelegraphTest attackTelegraph;

    protected virtual void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        attackTelegraph = GetComponent<EnemyAttackTelegraphTest>();
        // 적 루트의 원래 크기를 보존하면서 이동 방향에 따라 x축 부호만 변경합니다.
        initialScaleX = Mathf.Abs(transform.localScale.x);
        facingDirection = transform.localScale.x >= 0f ? 1 : -1;
        LookDirection = facingDirection > 0 ? Vector2.right : Vector2.left;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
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

        float direction;
        if (Player != null)
        {
            direction = Mathf.Sign(Player.position.x - transform.position.x);
        }
        else
        {
            // 플레이어를 찾지 못한 순찰 상태에서는 발 앞에 바닥이 있는지 확인합니다.
            if (Time.time >= nextGroundCheckTime && !HasGroundAhead())
            {
                Body.velocity = new Vector2(0f, Body.velocity.y);
                ReversePatrolDirection();
                return;
            }

            direction = moveDirection;
        }

        Body.velocity = new Vector2(direction * speed, Body.velocity.y);
        if (Mathf.Abs(direction) > .01f) SetFacingDirection(direction > 0f ? 1 : -1);
    }

    /// <summary>현재 순찰 진행 방향의 발 앞에서 아래로 Raycast하여 바닥 존재 여부를 확인합니다.</summary>
    private bool HasGroundAhead()
    {
        Vector2 origin = GetGroundCheckOrigin();
        return Physics2D.Raycast(origin, Vector2.down, groundCheckDownDistance, groundLayer).collider != null;
    }

    private Vector2 GetGroundCheckOrigin()
    {
        if (groundAheadCheck != null) return groundAheadCheck.position;

        Collider2D currentCollider = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
        float footY = currentCollider != null
            ? currentCollider.bounds.min.y + .05f
            : transform.position.y;
        return new Vector2(
            transform.position.x + moveDirection * groundCheckForwardDistance,
            footY);
    }

    /// <summary>낭떠러지나 벽을 만났을 때 순찰 방향과 자식 오브젝트 방향을 함께 반전합니다.</summary>
    private void ReversePatrolDirection()
    {
        if (Time.time < nextGroundCheckTime) return;

        moveDirection *= -1;
        SetFacingDirection(moveDirection);
        nextGroundCheckTime = Time.time + turnGroundCheckDelay;
    }

    /// <summary>적 루트와 모든 자식 오브젝트가 이동 방향을 바라보도록 좌우 반전합니다.</summary>
    private void SetFacingDirection(int direction)
    {
        LookDirection = direction > 0 ? Vector2.right : Vector2.left;
        if (facingDirection == direction) return;

        facingDirection = direction;
        Vector3 scale = transform.localScale;
        scale.x = initialScaleX * facingDirection;
        transform.localScale = scale;
    }

    protected virtual void FindPlayer()
    {
        Vector2 primaryDirection = LookDirection.x >= 0f ? Vector2.right : Vector2.left;
        PlayerHealth detectedPlayer = FindPlayerInArc(primaryDirection);
        if (detectedPlayer == null) detectedPlayer = FindPlayerInArc(-primaryDirection);

        // 매 프레임 감지 결과를 갱신하여 범위 밖의 플레이어를 계속 추적하지 않게 합니다.
        Player = detectedPlayer != null ? detectedPlayer.transform : null;
        if (detectedPlayer != null)
        {
            playerHealth = detectedPlayer;
            int detectedDirection = detectedPlayer.transform.position.x >= transform.position.x ? 1 : -1;
            SetFacingDirection(detectedDirection);
        }
    }

    private PlayerHealth FindPlayerInArc(Vector2 horizontalDirection)
    {
        int rayCount = Mathf.Max(2, detectionRayCount);
        for (int index = 0; index < rayCount; index++)
        {
            float ratio = index / (float)(rayCount - 1);
            float angleRadians = detectionArcAngle * ratio * Mathf.Deg2Rad;
            Vector2 rayDirection = new Vector2(
                horizontalDirection.x * Mathf.Cos(angleRadians),
                Mathf.Sin(angleRadians));

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                rayDirection,
                detectionDistance,
                detectionMask);
            PlayerHealth detectedPlayer = GetDetectedPlayer(hit);
            if (detectedPlayer != null) return detectedPlayer;
        }

        return null;
    }

    /// <summary>Raycast가 맞은 Collider 또는 부모에서 PlayerHealth를 찾아 반환합니다.</summary>
    private PlayerHealth GetDetectedPlayer(RaycastHit2D hit)
    {
        if (hit.collider == null) return null;
        return hit.collider.GetComponentInParent<PlayerHealth>();
    }

    /// <summary>중복 공격을 막고 공격 대기 시간이 포함된 코루틴을 시작합니다.</summary>
    public virtual void Attack()
    {
        if (isDead) return;

        if (attackTelegraph != null && attackTelegraph.isActiveAndEnabled)
        {
            attackTelegraph.Attack();
            return;
        }

        if (isAttacking) return;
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
        TakeDamage(amount, DamagePopupType.Normal);
    }

    public virtual void TakeDamage(int amount, DamagePopupType popupType)
    {
        if (isDead || amount <= 0) return;
        DamagePopup.Show(transform.position, amount, popupType);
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
        if (Player != null || collision.collider.CompareTag("Player")) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) <= .5f) continue;
            ReversePatrolDirection();
            return;
        }
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPosition != null ? attackPosition.position : transform.position, attackRange);
        Gizmos.color = Color.yellow;
        DrawDetectionArc(Vector2.right);
        DrawDetectionArc(Vector2.left);

        Vector3 groundOrigin = GetGroundCheckOrigin();
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(groundOrigin, groundOrigin + Vector3.down * groundCheckDownDistance);
    }

    private void DrawDetectionArc(Vector2 horizontalDirection)
    {
        int rayCount = Mathf.Max(2, detectionRayCount);
        for (int index = 0; index < rayCount; index++)
        {
            float ratio = index / (float)(rayCount - 1);
            float angleRadians = detectionArcAngle * ratio * Mathf.Deg2Rad;
            Vector2 rayDirection = new Vector2(
                horizontalDirection.x * Mathf.Cos(angleRadians),
                Mathf.Sin(angleRadians));
            Gizmos.DrawLine(
                transform.position,
                (Vector2)transform.position + rayDirection * detectionDistance);
        }
    }
}
