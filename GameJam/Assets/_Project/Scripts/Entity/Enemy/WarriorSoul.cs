using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarriorSoul : EnemyAttackTelegraphTest
{
    [SerializeField] private EnemyBase eb;
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashSpeed;
    [SerializeField] private Rigidbody2D body;

    protected override IEnumerator AttackRoutine()
    {
        eb.is37 = true;
        isAttacking = true;
        IsEvadeWindowOpen = true;
        ResolveAttackReferences();
        if (body == null) body = GetComponent<Rigidbody2D>();
        animator?.SetTrigger("PreAttack");

        yield return new WaitForSeconds(preAttackDelay);
        animator?.SetTrigger("Attack");

        float elapsedTime = 0f;
        bool hasDamagedPlayer = false;

        // EnemyBase가 방향에 따라 루트 Scale X를 반전시키므로 이를 사용합니다.
        float direction = transform.localScale.x >= 0f ? 1f : -1f;

        while (body != null && elapsedTime < dashDuration)
        {
            body.velocity = new Vector2(
                direction * dashSpeed,
                body.velocity.y
            );

            Vector2 center = attackPosition != null
                ? attackPosition.position
                : transform.position;

            Collider2D hit = Physics2D.OverlapBox(
                center,
                attackRange,
                0f,
                playerLayer
            );

            if (!hasDamagedPlayer && hit != null)
            {
                IDamageable target =
                    hit.GetComponentInParent<IDamageable>();

                if (target != null)
                {
                    target.TakeDamage(damage);
                    hasDamagedPlayer = true;
                }
            }

            elapsedTime += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        body.velocity = new Vector2(0f, body.velocity.y);
        IsEvadeWindowOpen = false;

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }
}
