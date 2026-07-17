using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 공격 활성 상태일 때 접촉한 플레이어에게 피해를 주는 보스의 손입니다.
/// 한 번의 공격 활성 시간에는 같은 대상에게 한 번만 피해를 줍니다.
/// </summary>
[DisallowMultipleComponent]
public sealed class HandEnemy : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private bool isAttackActive;
    [SerializeField, Min(0)] private int damage = 10;
    [SerializeField, Min(0f)] private float attackDuration = 1f;
    [SerializeField] private LayerMask playerLayer = 1 << 8;

    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
    private Coroutine attackRoutine;

    public bool IsAttackActive => isAttackActive;

    /// <summary>지정된 공격 시간 동안 접촉 피해를 활성화합니다.</summary>
    public void Attack()
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);

        attackRoutine = StartCoroutine(AttackRoutine());
    }

    /// <summary>애니메이션 이벤트 등에서 공격 상태를 직접 변경할 때 사용합니다.</summary>
    public void SetAttackActive(bool active)
    {
        if (active)
            damagedTargets.Clear();

        isAttackActive = active;
    }

    private IEnumerator AttackRoutine()
    {
        SetAttackActive(true);
        yield return new WaitForSeconds(attackDuration);
        SetAttackActive(false);
        attackRoutine = null;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    /// <summary>공격 중이고 Player 레이어라면 IDamageable에 한 번 피해를 줍니다.</summary>
    private void TryDamage(Collider2D targetCollider)
    {
        if (!isAttackActive || targetCollider == null)
            return;

        int targetLayerMask = 1 << targetCollider.gameObject.layer;
        if ((playerLayer.value & targetLayerMask) == 0)
            return;

        IDamageable target = targetCollider.GetComponentInParent<IDamageable>();
        if (target == null || !damagedTargets.Add(target))
            return;

        target.TakeDamage(damage);
    }

    private void OnDisable()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        SetAttackActive(false);
        damagedTargets.Clear();
    }
}
