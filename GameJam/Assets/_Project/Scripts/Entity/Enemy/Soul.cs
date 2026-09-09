using System.Collections;
using UnityEngine;

public class Soul : EnemyAttackTelegraphTest
{
    protected override IEnumerator AttackRoutine()
    {
        isAttacking = true;
        IsEvadeWindowOpen = true;
        ResolveAttackReferences();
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
}
