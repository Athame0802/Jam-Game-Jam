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
    [Tooltip("Warning 애니메이션을 보여준 뒤 실제 공격이 시작될 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float warningDuration = .85f;
    [SerializeField, Min(0f)] private float attackDuration = 1f;
    [SerializeField] private LayerMask playerLayer = 1 << 8;
    [SerializeField] private Animator animator;

    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
    private readonly Collider2D[] overlapResults = new Collider2D[4];
    private Coroutine actionRoutine;
    private SpriteRenderer handRenderer;
    private Collider2D handCollider;

    public bool IsAttackActive => isAttackActive;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        handRenderer = GetComponent<SpriteRenderer>();
        handCollider = GetComponent<Collider2D>();
    }

    /// <summary>Warning 애니메이션을 실행하고 끝나면 Attack을 자동 호출합니다.</summary>
    public void Warning()
    {
        gameObject.SetActive(true);
        SetRendererVisible(true);
        StopCurrentAction();
        SetAttackActive(false);
        animator?.ResetTrigger("Attack");
        animator?.SetTrigger("Warning");
        actionRoutine = StartCoroutine(WarningRoutine());
    }

    private IEnumerator WarningRoutine()
    {
        yield return new WaitForSeconds(warningDuration);

        actionRoutine = null;
        Attack();
    }

    /// <summary>실제 공격 애니메이션과 접촉 피해를 즉시 활성화합니다.</summary>
    public void Attack()
    {
        gameObject.SetActive(true);
        SetRendererVisible(true);
        StopCurrentAction();
        actionRoutine = StartCoroutine(AttackRoutine());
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
        animator?.SetTrigger("Attack");
        yield return new WaitForSeconds(attackDuration);

        SetAttackActive(false);
        animator?.Play("Hand_Idle", 0, 0f);
        SetRendererVisible(false);
        actionRoutine = null;
        gameObject.SetActive(false);
    }

    /// <summary>진행 중인 Warning 또는 Attack을 취소하고 손을 비활성화합니다.</summary>
    public void CancelAttack()
    {
        StopCurrentAction();
        SetAttackActive(false);

        if (animator != null)
        {
            animator.ResetTrigger("Warning");
            animator.ResetTrigger("Attack");
            animator.Play("Hand_Idle", 0, 0f);
        }

        SetRendererVisible(false);
        gameObject.SetActive(false);
    }

    private void StopCurrentAction()
    {
        if (actionRoutine == null)
            return;

        StopCoroutine(actionRoutine);
        actionRoutine = null;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    /// <summary>
    /// 공격 중에는 손 Collider가 Player 레이어와 겹치는지 매 물리 프레임 직접 검사합니다.
    /// </summary>
    private void FixedUpdate()
    {
        if (!isAttackActive || handCollider == null)
            return;

        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(playerLayer);
        contactFilter.useTriggers = true;

        int overlapCount = handCollider.OverlapCollider(contactFilter, overlapResults);
        for (int index = 0; index < overlapCount; index++)
            TryDamage(overlapResults[index]);
    }

    private void SetRendererVisible(bool visible)
    {
        if (handRenderer == null)
            handRenderer = GetComponent<SpriteRenderer>();

        if (handRenderer != null)
            handRenderer.enabled = visible;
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
        StopCurrentAction();
        SetAttackActive(false);
        damagedTargets.Clear();
        SetRendererVisible(false);

        if (animator != null)
        {
            animator.ResetTrigger("Warning");
            animator.ResetTrigger("Attack");
        }
    }
}
