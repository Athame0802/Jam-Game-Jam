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
    [Tooltip("박치기 사용 후 다시 사용할 수 있을 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float headbuttCooldown = 2f;

    private bool isHeadbuttSkillActive;
    private float nextHeadbuttTime;

    /// <summary>HeadbuttSkill 컴포넌트는 Shift가 아닌 R키 입력만 사용합니다.</summary>
    protected override bool ListenForDashInput => false;

    /// <summary>PlayerCurrent에서 HeadButt 스킬이 현재 활성화되어 있는지 나타냅니다.</summary>
    public bool IsHeadbuttSkillActive => isHeadbuttSkillActive;
    public float HeadbuttCooldownDuration => headbuttCooldown;
    public float HeadbuttCooldownRemaining => Mathf.Max(0f, nextHeadbuttTime - Time.time);

    protected override void OnEnable()
    {
        base.OnEnable();
        if (InputManager.Instance != null)
            InputManager.Instance.HeadbuttPressed += Headbutt;
        RefreshHeadbuttSkillState();
    }

    protected override void Start()
    {
        base.Start();
        if (InputManager.Instance == null) return;
        InputManager.Instance.HeadbuttPressed -= Headbutt;
        InputManager.Instance.HeadbuttPressed += Headbutt;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (InputManager.Instance != null)
            InputManager.Instance.HeadbuttPressed -= Headbutt;
    }

    protected override void OnSkillActiveChanged(Skill skill, bool active)
    {
        base.OnSkillActiveChanged(skill, active);
        if (skill == Skill.HeadButt) isHeadbuttSkillActive = active;
    }

    private void RefreshHeadbuttSkillState()
    {
        isHeadbuttSkillActive = playerCurrent != null
            && playerCurrent.IsSkillActive(Skill.HeadButt);
    }

    /// <summary>중복 실행을 막고 대시 후 박치기 충돌 판정을 시작합니다.</summary>
    public void Headbutt()
    {
        if (!isHeadbuttSkillActive || IsDashing || Time.time < nextHeadbuttTime) return;
        nextHeadbuttTime = Time.time + headbuttCooldown;
        SoundManager.TryPlay(Sound.PlayerHeadbutt);
        StartCoroutine(HeadbuttRoutine());
    }

    /// <summary>대시가 진행되는 동안 매 물리 프레임 적 피해와 약한 벽 파괴를 처리합니다.</summary>
    private IEnumerator HeadbuttRoutine()
    {
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        HashSet<IBreakable> brokenBlocks = new HashSet<IBreakable>();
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
        HashSet<IBreakable> brokenBlocks)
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
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target != null && damagedTargets.Add(target))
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

    private void BreakWeakBlocks(Vector2 center, HashSet<IBreakable> brokenBlocks)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, attackSize, 0f, weakBlockLayer);

        foreach (Collider2D hit in hits)
        {
            IBreakable breakable = hit.GetComponentInParent<IBreakable>();
            if (breakable != null && brokenBlocks.Add(breakable))
                breakable.Break();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = attackPosition != null ? attackPosition.position : transform.position;
        Gizmos.DrawWireCube(center, attackSize);
    }
}
