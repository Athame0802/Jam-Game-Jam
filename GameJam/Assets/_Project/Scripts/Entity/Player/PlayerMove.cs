using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>수평 이동, 바닥 감지, 기본 점프와 도깨비 이단 점프를 담당합니다.</summary>
public sealed class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpPower = 10f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(.5f, .1f);
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private Animator animator;
    [Tooltip("점프 키를 놓았을 때 공중에서 적용할 Rigidbody2D 중력 배율입니다.")]
    [SerializeField, Min(1f)] private float jumpReleasedGravityScale = 3f;

    [Header("Backstep")]
    [SerializeField, Min(0f)] private float backstepSpeed = 9f;
    [SerializeField, Min(0f)] private float backstepDuration = .18f;

    [HideInInspector] public int additionalJumpCount;
    private int currentAdditionalJumpCount;
    private Rigidbody2D body;
    private float initialScaleX;
    private bool isBackstepping;
    private bool wasGrounded;
    private int movementLockCount;

    public float Speed { get => speed; private set => speed = value; }
    public Vector3 MoveInput => InputManager.Instance != null ? InputManager.Instance.MoveInput : Vector3.zero;
    public int FacingDirection { get; private set; } = 1;
    public bool IsBackstepping => isBackstepping;
    public bool IsPlayerGrounded { get; private set; } = true;
    public bool IsMovementLocked => movementLockCount > 0;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        // 플레이어 루트의 원래 크기를 보존한 채 x축 부호만 방향에 따라 변경합니다.
        initialScaleX = Mathf.Abs(transform.localScale.x);
        FacingDirection = transform.localScale.x >= 0f ? 1 : -1;
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.JumpPressed += Jump;
            InputManager.Instance.JumpReleased += OnJumpReleased;
        }
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged += OnSkillChanged;
        RefreshJumpSkill();
    }

    private void Start()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.JumpPressed -= Jump;
            InputManager.Instance.JumpReleased -= OnJumpReleased;
            InputManager.Instance.JumpPressed += Jump;
            InputManager.Instance.JumpReleased += OnJumpReleased;
        }

        wasGrounded = IsGrounded();
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.JumpPressed -= Jump;
            InputManager.Instance.JumpReleased -= OnJumpReleased;
        }
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged -= OnSkillChanged;
    }

    /// <summary>물리 프레임마다 이동 속도를 적용하고 착지 시 추가 점프 횟수를 충전합니다.</summary>
    private void FixedUpdate()
    {
        Vector3 input = MoveInput;
        if (!isBackstepping && !IsMovementLocked)
        {
            body.velocity = new Vector2(input.x * Speed, body.velocity.y);
            if (Mathf.Abs(input.x) > .01f) SetFacingDirection(input.x > 0f ? 1 : -1);
        }

        bool grounded = IsGrounded();
        if (grounded && !wasGrounded)
            SoundManager.TryPlay(Sound.PlayerLand, .85f);

        wasGrounded = grounded;
        if (grounded)
        {
            currentAdditionalJumpCount = additionalJumpCount;
            body.gravityScale = 1f;
        }
    }

    /// <summary>대시 등의 외부 이동 스킬이 수평 속도를 제어하도록 일반 이동을 잠급니다.</summary>
    public void LockMovement() => movementLockCount++;

    /// <summary>외부 이동 스킬이 끝났을 때 일반 이동 잠금을 한 단계 해제합니다.</summary>
    public void UnlockMovement() => movementLockCount = Mathf.Max(0, movementLockCount - 1);

    private void Update()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", Mathf.Abs(MoveInput.x));
        animator.SetFloat("VerticalSpeed", body.velocity.y);
    }

    /// <summary>
    /// 플레이어 루트의 x축 스케일을 반전시켜 플레이어와 모든 자식 오브젝트가
    /// 이동 방향을 함께 바라보게 합니다.
    /// </summary>
    private void SetFacingDirection(int direction)
    {
        if (FacingDirection == direction) return;

        FacingDirection = direction;
        Vector3 scale = transform.localScale;
        scale.x = initialScaleX * FacingDirection;
        transform.localScale = scale;
    }

    /// <summary>바닥에서는 기본 점프를, 공중에서는 남은 추가 점프를 사용합니다.</summary>
    private void Jump()
    {
        if (isBackstepping || IsMovementLocked) return;

        bool grounded = IsGrounded();
        if (!grounded && currentAdditionalJumpCount <= 0) return;
        bool isAdditionalJump = !grounded;
        if (isAdditionalJump) currentAdditionalJumpCount--;
        body.gravityScale = 1f;
        body.velocity = new Vector2(body.velocity.x, jumpPower);
        SoundManager.TryPlay(
            isAdditionalJump ? Sound.PlayerDoubleJump : Sound.PlayerJump
        );
    }

    public void Backstep()
    {
        if (!isBackstepping) StartCoroutine(BackstepRoutine());
    }

    private System.Collections.IEnumerator BackstepRoutine()
    {
        isBackstepping = true;
        float direction = -FacingDirection;
        float endTime = Time.time + backstepDuration;

        while (Time.time < endTime)
        {
            body.velocity = new Vector2(direction * backstepSpeed, body.velocity.y);
            yield return new WaitForFixedUpdate();
        }

        body.velocity = new Vector2(0f, body.velocity.y);
        isBackstepping = false;
    }

    /// <summary>점프 키를 놓았을 때 공중이라면 중력을 높여 더 빠르게 낙하하게 합니다.</summary>
    private void OnJumpReleased()
    {
        if (!IsGrounded()) body.gravityScale = jumpReleasedGravityScale;
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;
        bool isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer) != null;
        IsPlayerGrounded = isGrounded;
        if (animator != null)
            animator.SetBool("IsGrounded", isGrounded);
        return isGrounded;
    }

    private void OnSkillChanged(Skill skill, bool active)
    {
        if (skill == Skill.DokkebiJump) RefreshJumpSkill();
    }

    private void RefreshJumpSkill()
    {
        additionalJumpCount = playerCurrent != null && playerCurrent.IsSkillActive(Skill.DokkebiJump) ? 1 : 0;
        currentAdditionalJumpCount = additionalJumpCount;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
