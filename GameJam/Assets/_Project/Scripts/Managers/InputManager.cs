using System;
using UnityEngine;

public sealed class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public Vector3 MoveInput { get; private set; }
    public event Action JumpPressed;
    public event Action AttackPressed;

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

    private void Update()
    {
        MoveInput = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f).normalized;

        if (Input.GetKeyDown(KeyCode.Space)) JumpPressed?.Invoke();
        if (Input.GetKeyDown(KeyCode.Mouse0)) AttackPressed?.Invoke();
    }
}
