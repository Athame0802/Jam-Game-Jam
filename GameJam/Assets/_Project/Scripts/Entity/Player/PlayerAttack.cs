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
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private Animator animator;
    [Tooltip("공격 후 다음 공격이 가능해질 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    private float nextAttackTime;

    /// <summary>도깨비불 스킬 배율까지 적용된 현재 최종 공격력입니다.</summary>
    public int CurrentDamage => Mathf.RoundToInt(damage * damageMultiplier);

    private void OnEnable()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed += Attack;
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged += OnSkillChanged;
        RefreshDamageMultiplier();
    }

    private void Start()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed -= Attack;
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed += Attack;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.AttackPressed -= Attack;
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
        int finalDamage = CurrentDamage;
        foreach (Collider2D hit in hits)
            if (hit.TryGetComponent(out IDamageable target)) target.TakeDamage(finalDamage);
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
    }
}
