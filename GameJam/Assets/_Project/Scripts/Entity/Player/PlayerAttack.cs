using System;
using UnityEngine;

/// <summary>
/// 공격 범위 안의 적을 찾아 기본 공격 피해를 적용하고,
/// 도깨비불 및 회피 성공 공격 배율을 반영합니다.
/// </summary>
public sealed class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private Transform attackPosition;
    [SerializeField] private Vector2 attackSize = Vector2.one;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Animator animator;

    [Tooltip("공격 후 다음 공격이 가능해질 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    [Header("Dokkebi Fire")]
    [SerializeField] private DokkebiFireVFX dokkebiFireVfx;

    [Header("Timed Evade")]
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField, Min(0f)] private float evadeCounterRange = 2f;
    [SerializeField, Min(0f)] private float evadeCounterRangePadding = 0.35f;
    [SerializeField, Min(0f)] private float successfulEvadeCooldown = 0.2f;
    [SerializeField, Min(0f)] private float failedEvadeCooldown = 3f;
    [SerializeField, Min(1f)] private float successfulEvadeAttackMultiplier = 1.5f;
    [SerializeField, Min(0f)] private float successfulEvadeInvincibility = 1f;

    private float nextAttackTime;
    private float nextEvadeTime;
    private float currentEvadeCooldownDuration;
    private bool hasSuccessfulEvadeAttackBonus;

    /// <summary>
    /// 공격이 정상적으로 시작될 때 발생합니다.
    /// 공격 쿨타임 또는 공중 상태로 취소되면 발생하지 않습니다.
    /// </summary>
    public event Action AttackPerformed;

    /// <summary>
    /// 도깨비불 배율까지 적용한 현재 기본 공격력입니다.
    /// 회피 성공 보너스는 실제 공격 시 별도로 적용됩니다.
    /// </summary>
    public int CurrentDamage =>
        Mathf.RoundToInt(damage * damageMultiplier);

    public float AttackCooldownDuration => attackCooldown;

    public float AttackCooldownRemaining =>
        Mathf.Max(0f, nextAttackTime - Time.time);

    public float EvadeCooldownDuration =>
        currentEvadeCooldownDuration;

    public float EvadeCooldownRemaining =>
        Mathf.Max(0f, nextEvadeTime - Time.time);

    public bool HasSuccessfulEvadeAttackBonus =>
        hasSuccessfulEvadeAttackBonus;

    public bool IsDokkebiFireActive =>
        playerCurrent != null &&
        playerCurrent.IsSkillActive(Skill.DokkebiFire);

    public Transform AttackEffectOrigin =>
        attackPosition != null ? attackPosition : transform;

    private void Awake()
    {
        if (playerMove == null)
            playerMove = GetComponent<PlayerMove>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (dokkebiFireVfx == null)
            dokkebiFireVfx = GetComponent<DokkebiFireVFX>();
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.AttackPressed += Attack;
            InputManager.Instance.EvadePressed += TryEvadeCounter;
        }

        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged += OnSkillChanged;

        RefreshDamageMultiplier();
        dokkebiFireVfx?.SetActive(IsDokkebiFireActive);
    }

    private void Start()
    {
        // InputManager가 PlayerAttack보다 늦게 생성되는 경우를 대비해
        // 기존 구독을 제거한 뒤 다시 구독합니다.
        if (InputManager.Instance != null)
        {
            InputManager.Instance.AttackPressed -= Attack;
            InputManager.Instance.AttackPressed += Attack;

            InputManager.Instance.EvadePressed -= TryEvadeCounter;
            InputManager.Instance.EvadePressed += TryEvadeCounter;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.AttackPressed -= Attack;
            InputManager.Instance.EvadePressed -= TryEvadeCounter;
        }

        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged -= OnSkillChanged;

        dokkebiFireVfx?.SetActive(false);
    }

    /// <summary>
    /// 공격 범위 안의 IDamageable 대상들에게 피해를 적용합니다.
    /// </summary>
    public void Attack()
    {
        // 공격 쿨타임 중에는 공격과 효과음 모두 실행하지 않습니다.
        if (Time.time < nextAttackTime)
            return;

        // 플레이어가 공중에 있다면 공격과 효과음을 실행하지 않습니다.
        if (playerMove != null && !playerMove.IsPlayerGrounded)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
            animator.SetTrigger("Attack");

        SoundManager.TryPlay(Sound.PlayerAttack);

        // 별도의 SFX 스크립트에 공격 실행을 알립니다.
        AttackPerformed?.Invoke();

        Vector2 center = attackPosition != null
            ? attackPosition.position
            : transform.position;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            center,
            attackSize,
            0f,
            enemyLayer
        );

        bool usesEvadeBonus =
            hasSuccessfulEvadeAttackBonus;

        bool usesDokkebiFire =
            IsDokkebiFireActive;

        float evadeMultiplier = usesEvadeBonus
            ? successfulEvadeAttackMultiplier
            : 1f;

        int finalDamage = Mathf.RoundToInt(
            damage *
            damageMultiplier *
            evadeMultiplier
        );

        DamagePopupType popupType = GetDamagePopupType(
            usesDokkebiFire,
            usesEvadeBonus
        );

        // 회피 성공 공격 보너스는 다음 공격 한 번에만 적용됩니다.
        hasSuccessfulEvadeAttackBonus = false;

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out IDamageable target))
                continue;

            if (target is IDamageableWithPopup styledTarget)
            {
                styledTarget.TakeDamage(
                    finalDamage,
                    popupType
                );
            }
            else
            {
                target.TakeDamage(finalDamage);
            }
        }
    }

    private static DamagePopupType GetDamagePopupType(
        bool usesDokkebiFire,
        bool usesEvadeBonus
    )
    {
        if (usesDokkebiFire && usesEvadeBonus)
            return DamagePopupType.DokkebiFireAndEvade;

        if (usesDokkebiFire)
            return DamagePopupType.DokkebiFire;

        if (usesEvadeBonus)
            return DamagePopupType.Evade;

        return DamagePopupType.Normal;
    }

    private void TryEvadeCounter()
    {
        if (Time.time < nextEvadeTime)
            return;

        float effectiveEvadeRange =
            evadeCounterRange + evadeCounterRangePadding;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            effectiveEvadeRange,
            enemyLayer
        );

        EnemyAttackTelegraphTest closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            EnemyAttackTelegraphTest enemy =
                hit.GetComponentInParent<EnemyAttackTelegraphTest>();

            if (enemy == null || !enemy.IsEvadeWindowOpen)
                continue;

            float distance = (
                (Vector2)enemy.transform.position -
                (Vector2)transform.position
            ).sqrMagnitude;

            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            closestEnemy = enemy;
        }

        bool succeeded =
            closestEnemy != null &&
            closestEnemy.TryEvade();

        if (succeeded)
        {
            hasSuccessfulEvadeAttackBonus = true;

            if (playerHealth != null)
            {
                playerHealth.GrantInvincibility(
                    successfulEvadeInvincibility
                );
            }
        }

        if (playerMove != null)
            playerMove.Backstep();

        SoundManager.TryPlay(Sound.PlayerEvade);

        currentEvadeCooldownDuration = succeeded
            ? successfulEvadeCooldown
            : failedEvadeCooldown;

        nextEvadeTime =
            Time.time + currentEvadeCooldownDuration;
    }

    private void OnSkillChanged(Skill skill, bool active)
    {
        if (skill == Skill.DokkebiFire)
        {
            RefreshDamageMultiplier();
            dokkebiFireVfx?.SetActive(active);
        }
    }

    private void RefreshDamageMultiplier()
    {
        damageMultiplier =
            playerCurrent != null &&
            playerCurrent.IsSkillActive(Skill.DokkebiFire)
                ? 1.2f
                : 1f;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 attackCenter = attackPosition != null
            ? attackPosition.position
            : transform.position;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            attackCenter,
            attackSize
        );

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position,
            evadeCounterRange + evadeCounterRangePadding
        );
    }
}
