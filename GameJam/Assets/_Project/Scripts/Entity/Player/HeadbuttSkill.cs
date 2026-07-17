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

    /// <summary>대시가 진행되는 동안 매 물리 프레임 적 피해와 약한 벽 파괴를 처리합니다.</summary>
    private IEnumerator HeadbuttRoutine()
    {
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        HashSet<WeakBlock> brokenBlocks = new HashSet<WeakBlock>();
        IEnumerator dashRoutine = DashRoutine();

        while (dashRoutine.MoveNext())
        {
            CheckHeadbuttHits(damagedTargets, brokenBlocks);
            yield return dashRoutine.Current;
        }

        // 마지막 물리 이동 이후의 충돌도 놓치지 않도록 한 번 더 검사합니다.
        CheckHeadbuttHits(damagedTargets, brokenBlocks);
    }

    private void CheckHeadbuttHits(
        HashSet<IDamageable> damagedTargets,
        HashSet<WeakBlock> brokenBlocks)
    {
        Vector2 center = attackPosition != null ? attackPosition.position : transform.position;
        DamageEnemies(center, damagedTargets);
        BreakWeakBlocks(center, brokenBlocks);
    }

    private void DamageEnemies(Vector2 center, HashSet<IDamageable> damagedTargets)
    {
        if (playerAttack == null)
        {
            Debug.LogWarning("HeadbuttSkill에 PlayerAttack이 연결되지 않았습니다.", this);
            return;
        }

        int headbuttDamage = Mathf.RoundToInt(playerAttack.CurrentDamage * 1.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target) && damagedTargets.Add(target))
            {
                DamagePopupType popupType = playerAttack.IsDokkebiFireActive
                    ? DamagePopupType.DokkebiFire
                    : DamagePopupType.Normal;

                if (target is IDamageableWithPopup styledTarget)
                    styledTarget.TakeDamage(headbuttDamage, popupType);
                else
                    target.TakeDamage(headbuttDamage);
            }
        }
    }

    private void BreakWeakBlocks(Vector2 center, HashSet<WeakBlock> brokenBlocks)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, weakBlockLayer);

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
