using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// DashSkill의 돌진을 실행한 뒤 전방 범위의 적에게 플레이어 공격력의 1.5배 피해를 주고
/// WeakBlock 레이어에 있는 약한 벽을 파괴하는 박치기 스킬입니다.
/// </summary>
public sealed class HeadbuttSkill : DashSkill
{
    [Header("박치기 공격")]
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private Transform attackPosition;
    [SerializeField] private Vector2 attackSize = Vector2.one;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask weakBlockLayer;

    /// <summary>중복 실행을 막고 대시 후 박치기 충돌 판정을 시작합니다.</summary>
    public void Headbutt()
    {
        if (!IsDashing) StartCoroutine(HeadbuttRoutine());
    }

    /// <summary>대시가 완전히 끝난 다음 적 피해와 약한 벽 파괴를 처리합니다.</summary>
    private IEnumerator HeadbuttRoutine()
    {
        yield return DashRoutine();

        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        DamageEnemies(center);
        BreakWeakBlocks(center);
    }

    private void DamageEnemies(Vector2 center)
    {
        if (playerAttack == null)
        {
            Debug.LogWarning("HeadbuttSkill에 PlayerAttack이 연결되지 않았습니다.", this);
            return;
        }

        int headbuttDamage = Mathf.RoundToInt(playerAttack.CurrentDamage * 1.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, enemyLayer);
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target) && damagedTargets.Add(target))
                target.TakeDamage(headbuttDamage);
        }
    }

    private void BreakWeakBlocks(Vector2 center)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, weakBlockLayer);
        HashSet<WeakBlock> brokenBlocks = new HashSet<WeakBlock>();

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out WeakBlock weakBlock) && brokenBlocks.Add(weakBlock))
                weakBlock.Break();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = attackPosition != null ? attackPosition.position : transform.position;
        Gizmos.DrawWireCube(center, attackSize);
    }
}
