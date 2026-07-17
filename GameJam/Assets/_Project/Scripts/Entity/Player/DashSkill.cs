using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>현재 바라보는 방향으로 기본 이동 속도와 추가 속도를 합쳐 일정 시간 돌진합니다.</summary>
public class DashSkill : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float dashDuration = .25f;
    [Tooltip("대시 사용 후 다시 사용할 수 있을 때까지의 시간입니다.")]
    [SerializeField, Min(0f)] private float dashCooldown = 1f;
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] protected PlayerCurrent playerCurrent;
    [SerializeField] private Animator animator;

    private Rigidbody2D body;
    private bool isDashSkillActive;
    private float nextDashTime;

    /// <summary>HeadbuttSkill에서는 Shift 대시 입력을 중복 구독하지 않도록 재정의합니다.</summary>
    protected virtual bool ListenForDashInput => true;

    /// <summary>PlayerCurrent에서 Dash 스킬이 현재 활성화되어 있는지 나타냅니다.</summary>
    public bool IsDashSkillActive => isDashSkillActive;
    public float DashCooldownDuration => dashCooldown;
    public float DashCooldownRemaining => Mathf.Max(0f, nextDashTime - Time.time);

    /// <summary>현재 대시가 진행 중인지 나타냅니다. 파생 스킬에서 중복 실행 방지에 사용합니다.</summary>
    protected bool IsDashing { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        // 프리팹이나 테스트 씬에서 Inspector 연결이 빠져도 플레이어 Animator를 자동으로 찾습니다.
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    protected virtual void OnEnable()
    {
        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged += OnSkillActiveChanged;
        if (ListenForDashInput && InputManager.Instance != null)
            InputManager.Instance.DashPressed += Dash;

        RefreshDashSkillState();
    }

    protected virtual void Start()
    {
        // InputManager보다 먼저 활성화된 경우에도 이벤트가 한 번만 등록되도록 보정합니다.
        if (!ListenForDashInput || InputManager.Instance == null) return;
        InputManager.Instance.DashPressed -= Dash;
        InputManager.Instance.DashPressed += Dash;
    }

    protected virtual void OnDisable()
    {
        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged -= OnSkillActiveChanged;
        if (ListenForDashInput && InputManager.Instance != null)
            InputManager.Instance.DashPressed -= Dash;
    }

    /// <summary>이미 돌진 중이 아닐 때 돌진 코루틴을 시작합니다.</summary>
    public virtual void Dash()
    {
        if (!isDashSkillActive || IsDashing || Time.time < nextDashTime) return;
        nextDashTime = Time.time + dashCooldown;
        SoundManager.TryPlay(Sound.PlayerDash, .85f);
        StartCoroutine(DashRoutine());
    }

    /// <summary>Dash 스킬 상태가 변경됐을 때 대시 사용 가능 여부를 갱신합니다.</summary>
    protected virtual void OnSkillActiveChanged(Skill skill, bool active)
    {
        if (skill == Skill.Dash) isDashSkillActive = active;
    }

    /// <summary>게임 시작 시 PlayerCurrent에 저장된 Dash 구매 상태를 불러옵니다.</summary>
    private void RefreshDashSkillState()
    {
        isDashSkillActive = playerCurrent != null && playerCurrent.IsSkillActive(Skill.Dash);
    }

    /// <summary>대시가 끝날 때까지 기다릴 수 있도록 파생 클래스에 공개된 대시 코루틴입니다.</summary>
    protected IEnumerator DashRoutine()
    {
        IsDashing = true;
        // Animator가 없는 테스트 오브젝트에서도 이동 기능 자체는 정상 작동해야 합니다.
        if (animator != null)
            animator.SetTrigger("Dash");

        if (playerMove != null) playerMove.LockMovement();

        float endTime = Time.time + dashDuration;
        int direction = playerMove != null ? playerMove.FacingDirection : 1;
        float baseSpeed = playerMove != null ? playerMove.Speed : 0f;

        try
        {
            while (Time.time < endTime)
            {
                body.velocity = new Vector2(direction * (baseSpeed + speed), 0);
                yield return new WaitForFixedUpdate();
            }
        }
        finally
        {
            if (playerMove != null) playerMove.UnlockMovement();
            IsDashing = false;
        }
    }
}
