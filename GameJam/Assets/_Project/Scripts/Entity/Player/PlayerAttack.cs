using UnityEngine;

public sealed class PlayerAttack : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private Transform attackPosition;
    [SerializeField] private Vector2 attackSize = Vector2.one;
    [SerializeField] private LayerMask enemyLayer;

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

    public void Attack()
    {
        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, enemyLayer);
        int finalDamage = Mathf.RoundToInt(damage * damageMultiplier);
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
