using System;
using UnityEngine;

/// <summary>기본 Input API에서 이동, 점프, 공격 입력을 읽어 게임 객체에 전달하는 싱글톤입니다.</summary>
public sealed class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public Vector3 MoveInput { get; private set; }
    public event Action JumpPressed;
    public event Action JumpReleased;
    public event Action AttackPressed;
    public event Action EvadePressed;
    public event Action DashPressed;
    public event Action HeadbuttPressed;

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

    /// <summary>이동 축을 갱신하고 스페이스 및 좌클릭 입력 이벤트를 호출합니다.</summary>
    private void Update()
    {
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
