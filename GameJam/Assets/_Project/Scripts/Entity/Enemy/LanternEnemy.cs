using System.Collections;
using UnityEngine;

/// <summary>
/// 공격 위치에서 탄환을 현재 바라보는 방향으로 발사합니다.
/// 탄환은 매번 생성하지 않고 비활성화 후 다시 사용하는 단일 오브젝트 방식입니다.
/// </summary>
public sealed class LanternEnemy : EnemyAttackTelegraphTest
{
    [Header("Bullet Settings")]
    [Tooltip("발사할 탄환 프리팹 또는 씬의 탄환 오브젝트입니다.")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private SpriteRenderer bulletSprite;
    [SerializeField] private SpriteRenderer meSprite;
    [Tooltip("비워두면 EnemyAttackTelegraphTest의 Attack Position에서 발사합니다.")]
    [SerializeField] private Transform bulletSpawnPosition;
    [SerializeField, Min(0f)] private float bulletSpeed = 8f;
    [Tooltip("발사된 탄환이 비활성화될 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float bulletLifetime = 3f;

    private GameObject bulletInstance;
    private Rigidbody2D bulletBody;
    private Collider2D bulletCollider;
    private EnemyBase enemyBase;
    private Coroutine bulletLifetimeRoutine;
    private readonly Collider2D[] bulletHitResults = new Collider2D[4];

    protected override void Awake()
    {
        base.Awake();
        enemyBase = GetComponent<EnemyBase>();
        PrepareBullet();
    }

    /// <summary>공격 경고 후 탄환을 발사하고 공격 쿨타임을 적용합니다.</summary>
    protected override IEnumerator AttackRoutine()
    {
        isAttacking = true;
        IsEvadeWindowOpen = true;
        animator?.SetTrigger("PreAttack");

        yield return new WaitForSeconds(preAttackDelay);

        IsEvadeWindowOpen = false;
        animator?.SetTrigger("Attack");
        FireBullet();

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    /// <summary>
    /// 프리팹이면 한 번만 생성하고, 씬 오브젝트이면 해당 오브젝트를 그대로 재사용합니다.
    /// </summary>
    private void PrepareBullet()
    {
        if (bullet == null)
        {
            Debug.LogWarning("LanternEnemy의 Bullet이 연결되지 않았습니다.", this);
            return;
        }

        bulletInstance = bullet.scene.IsValid()
            ? bullet
            : Instantiate(bullet);

        // 적의 자식으로 연결된 탄환도 발사 후 부모 이동의 영향을 받지 않게 분리합니다.
        bulletInstance.transform.SetParent(null, true);
        bulletBody = bulletInstance.GetComponent<Rigidbody2D>();
        bulletCollider = bulletInstance.GetComponent<Collider2D>();

        if (bulletBody == null)
        {
            Debug.LogError("LanternEnemy의 Bullet에는 Rigidbody2D가 필요합니다.", bulletInstance);
            bulletInstance.SetActive(false);
            return;
        }

        if (bulletCollider == null)
            bulletCollider = CreateBulletCollider();

        if (playerLayer.value == 0)
            Debug.LogWarning("LanternEnemy의 Player Layer가 Nothing으로 설정되어 있습니다.", this);

        DeactivateBullet();
    }

    /// <summary>
    /// 탄환에 Collider2D가 없으면 Sprite 크기에 맞춘 Trigger BoxCollider2D를 생성합니다.
    /// </summary>
    private Collider2D CreateBulletCollider()
    {
        BoxCollider2D generatedCollider = bulletInstance.AddComponent<BoxCollider2D>();
        generatedCollider.isTrigger = true;

        SpriteRenderer bulletRenderer = bulletInstance.GetComponent<SpriteRenderer>();
        if (bulletRenderer != null && bulletRenderer.sprite != null)
        {
            generatedCollider.size = bulletRenderer.sprite.bounds.size;
            generatedCollider.offset = bulletRenderer.sprite.bounds.center;
        }

        return generatedCollider;
    }

    /// <summary>비활성화된 탄환을 발사 위치로 옮긴 후 속도를 적용합니다.</summary>
    private void FireBullet()
    {
        if (bulletInstance == null)
            PrepareBullet();

        if (bulletInstance == null || bulletBody == null)
            return;

        if (bulletLifetimeRoutine != null)
        {
            StopCoroutine(bulletLifetimeRoutine);
            bulletLifetimeRoutine = null;
        }

        if (bulletInstance.activeSelf)
            DeactivateBullet();

        Transform spawn = bulletSpawnPosition != null
            ? bulletSpawnPosition
            : attackPosition;
        Vector2 spawnPosition = spawn != null
            ? spawn.position
            : transform.position;
        Quaternion spawnRotation = spawn != null
            ? spawn.rotation
            : Quaternion.identity;

        bulletInstance.transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        bulletInstance.SetActive(true);
        bulletBody.position = spawnPosition;
        bulletBody.velocity = GetFireDirection() * bulletSpeed;
        bulletSprite.flipX = !meSprite.flipX;

        bulletLifetimeRoutine = StartCoroutine(DeactivateBulletAfterLifetime());
    }

    /// <summary>EnemyBase의 방향을 우선 사용하고, 없으면 루트 스케일 방향을 사용합니다.</summary>
    private Vector2 GetFireDirection()
    {
        if (enemyBase != null && Mathf.Abs(enemyBase.LookDirection.x) > .01f)
            return enemyBase.LookDirection.x > 0f ? Vector2.right : Vector2.left;

        return transform.lossyScale.x >= 0f ? Vector2.right : Vector2.left;
    }

    private IEnumerator DeactivateBulletAfterLifetime()
    {
        float elapsedTime = 0f;

        while (elapsedTime < bulletLifetime
               && bulletInstance != null
               && bulletInstance.activeSelf)
        {
            // 탄환 자체를 공격 위치로 사용하여 활성 시간 동안 매 물리 프레임 접촉을 검사합니다.
            if (TryDamagePlayerAtBullet())
            {
                bulletLifetimeRoutine = null;
                DeactivateBullet();
                yield break;
            }

            yield return new WaitForFixedUpdate();
            elapsedTime += Time.fixedDeltaTime;
        }

        bulletLifetimeRoutine = null;
        DeactivateBullet();
    }

    /// <summary>
    /// 탄환 Collider2D가 Player 레이어와 실제로 겹쳤는지 검사합니다.
    /// Collider2D가 없으면 탄환 위치를 중심으로 Attack Range 크기의 박스를 사용합니다.
    /// </summary>
    private bool TryDamagePlayerAtBullet()
    {
        if (bulletInstance == null || !bulletInstance.activeSelf)
            return false;

        if (bulletCollider != null)
        {
            ContactFilter2D contactFilter = new ContactFilter2D();
            contactFilter.SetLayerMask(playerLayer);
            contactFilter.useTriggers = true;

            int hitCount = bulletCollider.OverlapCollider(contactFilter, bulletHitResults);
            for (int index = 0; index < hitCount; index++)
            {
                if (TryDamageTarget(bulletHitResults[index]))
                    return true;
            }

            return false;
        }

        Collider2D hit = Physics2D.OverlapBox(
            bulletInstance.transform.position,
            attackRange,
            bulletInstance.transform.eulerAngles.z,
            playerLayer);

        return TryDamageTarget(hit);
    }

    /// <summary>감지한 Collider의 부모에서 IDamageable을 찾아 한 번 피해를 적용합니다.</summary>
    private bool TryDamageTarget(Collider2D hit)
    {
        if (hit == null)
            return false;

        IDamageable target = hit.GetComponentInParent<IDamageable>();
        if (target == null)
            return false;

        target.TakeDamage(damage);
        return true;
    }

    /// <summary>탄환의 물리 속도를 초기화하고 비활성화해 다음 공격에 재사용합니다.</summary>
    private void DeactivateBullet()
    {
        if (bulletBody != null)
        {
            bulletBody.velocity = Vector2.zero;
            bulletBody.angularVelocity = 0f;
        }

        if (bulletInstance != null)
            bulletInstance.SetActive(false);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (bulletLifetimeRoutine != null)
        {
            StopCoroutine(bulletLifetimeRoutine);
            bulletLifetimeRoutine = null;
        }

        DeactivateBullet();
    }

    private void OnDestroy()
    {
        if (bulletInstance != null)
            Destroy(bulletInstance);
    }
}
