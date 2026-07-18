using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 손 공격 선택, 체력 단계별 몬스터 소환, 공중 무적 상태를 관리하는 고정형 보스입니다.
/// </summary>
[DisallowMultipleComponent]
public sealed class BossEnemy : MonoBehaviour, IDamageable
{
    [Serializable]
    private sealed class SummonPhase
    {
        [Tooltip("현재 체력이 이 비율 이하가 되면 소환 단계를 시작합니다.")]
        [Range(0f, 100f)] public float healthPercent = 50f;
        [Min(0)] public int spawnCount = 3;

        [NonSerialized] public bool triggered;
    }

    [Header("Health")]
    [SerializeField, Min(1)] private int maxHealth = 100;

    [Header("Hand Attack")]
    [Tooltip("보스가 제어할 손입니다. 기본 크기는 12입니다.")]
    [SerializeField] private HandEnemy[] hands = new HandEnemy[12];
    [SerializeField, Min(.01f)] private float handAttackInterval = 3f;
    [SerializeField, Range(1, 12)] private int handAttackCount = 5;

    [Header("Summon Phase")]
    [Tooltip("각 체력 비율에서 소환할 몬스터 수를 설정합니다.")]
    [SerializeField] private SummonPhase[] summonPhases =
    {
        new SummonPhase { healthPercent = 50f, spawnCount = 3 },
        new SummonPhase { healthPercent = 5f, spawnCount = 5 }
    };
    [Tooltip("몬스터가 생성될 두 위치입니다.")]
    [SerializeField] private Transform[] spawnPoints = new Transform[2];
    [Tooltip("무작위로 선택할 몬스터 프리팹입니다. 기본 크기는 3입니다.")]
    [SerializeField] private GameObject[] summonPrefabs = new GameObject[3];
    [SerializeField, Min(0f)] private float airborneHeight = 4f;
    [SerializeField, Min(.01f)] private float verticalMoveSpeed = 3f;

    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private int currentHealth;
    private Vector3 groundPosition;
    private Coroutine handAttackRoutine;
    private Coroutine summonRoutine;
    private bool isInvulnerable;
    private bool isSummoning;
    private bool isDead;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsInvulnerable => isInvulnerable;
    public bool IsSummoning => isSummoning;

    private void Awake()
    {
        currentHealth = maxHealth;
        groundPosition = transform.position;
        EnsureDamageCollider();
    }

    /// <summary>
    /// 보스가 PlayerAttack의 OverlapBox에 감지될 수 있도록 Collider2D가 없으면 자동 생성합니다.
    /// </summary>
    private void EnsureDamageCollider()
    {
        if (GetComponent<Collider2D>() != null)
            return;

        BoxCollider2D generatedCollider = gameObject.AddComponent<BoxCollider2D>();
        SpriteRenderer bossRenderer = GetComponent<SpriteRenderer>();
        if (bossRenderer != null && bossRenderer.sprite != null)
        {
            generatedCollider.size = bossRenderer.sprite.bounds.size;
            generatedCollider.offset = bossRenderer.sprite.bounds.center;
        }
    }

    private void OnEnable()
    {
        if (!isDead && handAttackRoutine == null)
            handAttackRoutine = StartCoroutine(HandAttackLoop());
    }

    /// <summary>보스가 살아 있고 무적 상태가 아닐 때 체력을 감소시킵니다.</summary>
    public void TakeDamage(int damage)
    {
        if (isDead || isInvulnerable || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        DamagePopup.Show(transform.position, damage, DamagePopupType.Normal);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        TryStartNextSummonPhase();
    }

    /// <summary>설정된 간격마다 중복되지 않는 손을 무작위로 골라 공격시킵니다.</summary>
    private IEnumerator HandAttackLoop()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(handAttackInterval);

            if (!isSummoning)
                AttackRandomHands();
        }

        handAttackRoutine = null;
    }

    private void AttackRandomHands()
    {
        List<HandEnemy> availableHands = new List<HandEnemy>();
        foreach (HandEnemy hand in hands)
        {
            if (hand != null)
                availableHands.Add(hand);
        }

        int attackCount = Mathf.Min(handAttackCount, availableHands.Count);
        for (int index = 0; index < attackCount; index++)
        {
            int randomIndex = UnityEngine.Random.Range(index, availableHands.Count);
            HandEnemy selectedHand = availableHands[randomIndex];
            availableHands[randomIndex] = availableHands[index];
            availableHands[index] = selectedHand;
            selectedHand.Warning();
        }
    }

    /// <summary>현재 체력 이하로 진입한 소환 단계 중 가장 높은 단계를 먼저 실행합니다.</summary>
    private void TryStartNextSummonPhase()
    {
        if (isDead || isSummoning || summonPhases == null || maxHealth <= 0)
            return;

        float currentHealthPercent = currentHealth / (float)maxHealth * 100f;
        SummonPhase nextPhase = null;

        foreach (SummonPhase phase in summonPhases)
        {
            if (phase == null || phase.triggered || currentHealthPercent > phase.healthPercent)
                continue;

            if (nextPhase == null || phase.healthPercent > nextPhase.healthPercent)
                nextPhase = phase;
        }

        if (nextPhase == null)
            return;

        nextPhase.triggered = true;
        summonRoutine = StartCoroutine(SummonPhaseRoutine(nextPhase));
    }

    private IEnumerator SummonPhaseRoutine(SummonPhase phase)
    {
        isSummoning = true;
        isInvulnerable = true;
        DeactivateAllHands();

        Vector3 airbornePosition = groundPosition + Vector3.up * airborneHeight;
        yield return MoveBossTo(airbornePosition);

        SpawnEnemies(phase.spawnCount);

        // 소환된 모든 적 GameObject가 파괴될 때까지 공중 무적 상태를 유지합니다.
        while (!isDead)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);
            if (spawnedEnemies.Count == 0)
                break;

            yield return null;
        }

        if (isDead)
            yield break;

        yield return MoveBossTo(groundPosition);

        isInvulnerable = false;
        isSummoning = false;
        summonRoutine = null;

        // 한 번의 큰 피해로 여러 체력 단계를 통과했으면 다음 단계를 이어서 확인합니다.
        TryStartNextSummonPhase();
    }

    private IEnumerator MoveBossTo(Vector3 targetPosition)
    {
        while (!isDead && (transform.position - targetPosition).sqrMagnitude > .0001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                verticalMoveSpeed * Time.deltaTime);
            yield return null;
        }

        if (!isDead)
            transform.position = targetPosition;
    }

    /// <summary>두 스폰 지점을 번갈아 사용하고 프리팹은 매번 무작위로 선택합니다.</summary>
    private void SpawnEnemies(int spawnCount)
    {
        spawnedEnemies.Clear();

        List<Transform> validSpawnPoints = new List<Transform>();
        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint != null)
                validSpawnPoints.Add(spawnPoint);
        }

        List<GameObject> validPrefabs = new List<GameObject>();
        foreach (GameObject summonPrefab in summonPrefabs)
        {
            if (summonPrefab != null)
                validPrefabs.Add(summonPrefab);
        }

        if (validSpawnPoints.Count == 0 || validPrefabs.Count == 0)
        {
            Debug.LogWarning("BossEnemy의 Spawn Points 또는 Summon Prefabs가 설정되지 않았습니다.", this);
            return;
        }

        int firstSpawnPoint = UnityEngine.Random.Range(0, validSpawnPoints.Count);
        for (int index = 0; index < spawnCount; index++)
        {
            Transform spawnPoint = validSpawnPoints[(firstSpawnPoint + index) % validSpawnPoints.Count];
            GameObject prefab = validPrefabs[UnityEngine.Random.Range(0, validPrefabs.Count)];
            GameObject spawnedEnemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            spawnedEnemies.Add(spawnedEnemy);
        }
    }

    private void DeactivateAllHands()
    {
        foreach (HandEnemy hand in hands)
        {
            if (hand != null)
                hand.CancelAttack();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        DeactivateAllHands();
        GameManager.Instance.LoadNextStage();
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        DeactivateAllHands();
        handAttackRoutine = null;
        summonRoutine = null;
    }
}
