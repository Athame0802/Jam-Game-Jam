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

    [HideInInspector] public int additionalJumpCount;
    private int currentAdditionalJumpCount;
    private Rigidbody2D body;

    public float Speed { get => speed; private set => speed = value; }
    public Vector3 MoveInput => InputManager.Instance != null ? InputManager.Instance.MoveInput : Vector3.zero;
    public int FacingDirection { get; private set; } = 1;

    private void Awake() => body = GetComponent<Rigidbody2D>();

    private void OnEnable()
    {
        if (InputManager.Instance != null) InputManager.Instance.JumpPressed += Jump;
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged += OnSkillChanged;
        RefreshJumpSkill();
    }

    private void Start()
    {
        if (InputManager.Instance != null) InputManager.Instance.JumpPressed -= Jump;
        if (InputManager.Instance != null) InputManager.Instance.JumpPressed += Jump;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null) InputManager.Instance.JumpPressed -= Jump;
        if (playerCurrent != null) playerCurrent.OnSkillActiveChanged -= OnSkillChanged;
    }

    /// <summary>물리 프레임마다 이동 속도를 적용하고 착지 시 추가 점프 횟수를 충전합니다.</summary>
    private void FixedUpdate()
    {
        Vector3 input = MoveInput;
        body.velocity = new Vector2(input.x * Speed, body.velocity.y);
        if (Mathf.Abs(input.x) > .01f) FacingDirection = input.x > 0f ? 1 : -1;

        if (IsGrounded()) currentAdditionalJumpCount = additionalJumpCount;
    }

    /// <summary>바닥에서는 기본 점프를, 공중에서는 남은 추가 점프를 사용합니다.</summary>
    private void Jump()
    {
        bool grounded = IsGrounded();
        if (!grounded && currentAdditionalJumpCount <= 0) return;
        if (!grounded) currentAdditionalJumpCount--;
        body.velocity = new Vector2(body.velocity.x, jumpPower);
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer) != null;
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
