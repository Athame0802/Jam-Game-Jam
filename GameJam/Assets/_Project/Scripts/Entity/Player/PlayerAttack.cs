using UnityEngine;

/// <summary>공격 범위 안의 적을 찾아 기본 공격 피해를 적용하고 도깨비불 배율을 반영합니다.</summary>
public sealed class PlayerAttack : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private Transform attackPosition;
    [SerializeField] private Vector2 attackSize = Vector2.one;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField, Min(0f)] private float evadeCounterRange = 2f;
    [SerializeField, Min(0f)] private float evadeCounterRangePadding = .35f;

    [Header("Timed Evade")]
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField, Min(0f)] private float successfulEvadeCooldown = .2f;
    [SerializeField, Min(0f)] private float failedEvadeCooldown = 3f;
    [SerializeField, Min(1f)] private float successfulEvadeAttackMultiplier = 1.5f;
    [SerializeField, Min(0f)] private float successfulEvadeInvincibility = 1f;

    private float nextEvadeTime;
    private float currentEvadeCooldownDuration;
    private bool hasSuccessfulEvadeAttackBonus;
    [SerializeField] private Animator animator;
    [Tooltip("공격 후 다음 공격이 가능해질 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    private float nextAttackTime;

    /// <summary>도깨비불 스킬 배율까지 적용된 현재 최종 공격력입니다.</summary>
    public int CurrentDamage => Mathf.RoundToInt(damage * damageMultiplier);
    public float AttackCooldownDuration => attackCooldown;
    public float AttackCooldownRemaining => Mathf.Max(0f, nextAttackTime - Time.time);
    public float EvadeCooldownDuration => currentEvadeCooldownDuration;
    public float EvadeCooldownRemaining => Mathf.Max(0f, nextEvadeTime - Time.time);
    public bool HasSuccessfulEvadeAttackBonus => hasSuccessfulEvadeAttackBonus;
    public bool IsDokkebiFireActive => playerCurrent != null && playerCurrent.IsSkillActive(Skill.DokkebiFire);

    private void Awake()
    {
        if (playerMove == null) playerMove = GetComponent<PlayerMove>();
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed += Attack;
        if (InputManager.Instance != null) InputManager.Instance.EvadePressed += TryEvadeCounter;
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged += OnSkillChanged;
        RefreshDamageMultiplier();
    }

    private void Start()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed -= Attack;
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed += Attack;
        if (InputManager.Instance != null) InputManager.Instance.EvadePressed -= TryEvadeCounter;
        if (InputManager.Instance != null) InputManager.Instance.EvadePressed += TryEvadeCounter;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed -= Attack;
        if (InputManager.Instance != null) InputManager.Instance.EvadePressed -= TryEvadeCounter;
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged -= OnSkillChanged;
    }

    /// <summary>OverlapBox 안에서 IDamageable을 구현한 모든 적에게 계산된 피해를 줍니다.</summary>
    public void Attack()
    {
        if (Time.time < nextAttackTime) return;
        if (playerMove != null && !playerMove.IsPlayerGrounded) return;

        nextAttackTime = Time.time + attackCooldown;
        animator?.SetTrigger("Attack");

        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, enemyLayer);
        bool usesEvadeBonus = hasSuccessfulEvadeAttackBonus;
        bool usesDokkebiFire = IsDokkebiFireActive;
        float evadeMultiplier = usesEvadeBonus ? successfulEvadeAttackMultiplier : 1f;
        int finalDamage = Mathf.RoundToInt(damage * damageMultiplier * evadeMultiplier);
        DamagePopupType popupType = GetDamagePopupType(usesDokkebiFire, usesEvadeBonus);
        hasSuccessfulEvadeAttackBonus = false;

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out IDamageable target)) continue;

            if (target is IDamageableWithPopup styledTarget)
                styledTarget.TakeDamage(finalDamage, popupType);
            else
                target.TakeDamage(finalDamage);
        }
    }

    private static DamagePopupType GetDamagePopupType(bool usesDokkebiFire, bool usesEvadeBonus)
    {
        if (usesDokkebiFire && usesEvadeBonus) return DamagePopupType.DokkebiFireAndEvade;
        if (usesDokkebiFire) return DamagePopupType.DokkebiFire;
        if (usesEvadeBonus) return DamagePopupType.Evade;
        return DamagePopupType.Normal;
    }

    private void TryEvadeCounter()
    {
        if (Time.time < nextEvadeTime) return;

        float effectiveEvadeRange = evadeCounterRange + evadeCounterRangePadding;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, effectiveEvadeRange, enemyLayer);
        EnemyAttackTelegraphTest closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            EnemyAttackTelegraphTest enemy = hit.GetComponentInParent<EnemyAttackTelegraphTest>();
            if (enemy == null || !enemy.IsEvadeWindowOpen) continue;

            float distance = ((Vector2)enemy.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (distance >= closestDistance) continue;

            closestDistance = distance;
            closestEnemy = enemy;
        }

        bool succeeded = closestEnemy != null && closestEnemy.TryEvade();
        if (succeeded)
        {
            hasSuccessfulEvadeAttackBonus = true;
            if (playerHealth != null)
                playerHealth.GrantInvincibility(successfulEvadeInvincibility);
        }

        if (playerMove != null) playerMove.Backstep();
        currentEvadeCooldownDuration = succeeded ? successfulEvadeCooldown : failedEvadeCooldown;
        nextEvadeTime = Time.time + currentEvadeCooldownDuration;
    }

    private void OnSkillChanged(Skill skill, bool active)
    {
        if (skill == Skill.DokkebiFire) RefreshDamageMultiplier();
    }

    private void RefreshDamageMultiplier()
    {
        damageMultiplier = playerCurrent != null && playerCurrent.IsSkillActive(Skill.DokkebiFire) ? 1.2f : 1f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPosition != null ? attackPosition.position : transform.position, attackSize);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, evadeCounterRange + evadeCounterRangePadding);
    }
}
