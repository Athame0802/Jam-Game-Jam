using System;
using UnityEngine;

/// <summary>기본 Input API에서 이동, 점프, 공격 입력을 읽어 게임 객체에 전달하는 싱글톤입니다.</summary>
public sealed class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public Vector3 MoveInput { get; private set; }
    public bool IsGameplayInputEnabled { get; private set; } = true;
    public event Action JumpPressed;
    public event Action JumpReleased;
    public event Action AttackPressed;
    public event Action EvadePressed;
    public event Action DashPressed;
    public event Action HeadbuttPressed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDisable()
    {
        MoveInput = Vector3.zero;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>
    /// InputManager 자체는 활성 상태로 유지하면서 이동, 점프, 공격, 스킬 입력만 잠급니다.
    /// 상점처럼 UI 입력을 계속 받아야 하는 상황에서 사용합니다.
    /// </summary>
    public void SetGameplayInputEnabled(bool enabled)
    {
        IsGameplayInputEnabled = enabled;

        if (!enabled)
            MoveInput = Vector3.zero;
    }

    /// <summary>이동 축을 갱신하고 스페이스 및 좌클릭 입력 이벤트를 호출합니다.</summary>
    private void Update()
    {
        if (!IsGameplayInputEnabled)
        {
            MoveInput = Vector3.zero;
            return;
        }

        MoveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f).normalized;

        if (Input.GetKeyDown(KeyCode.Space)) JumpPressed?.Invoke();
        if (Input.GetKeyUp(KeyCode.Space)) JumpReleased?.Invoke();
        if (Input.GetKeyDown(KeyCode.Mouse0)) AttackPressed?.Invoke();
        if (Input.GetKeyDown(KeyCode.F)) EvadePressed?.Invoke();
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            DashPressed?.Invoke();
        if (Input.GetKeyDown(KeyCode.R)) HeadbuttPressed?.Invoke();
    }
}
