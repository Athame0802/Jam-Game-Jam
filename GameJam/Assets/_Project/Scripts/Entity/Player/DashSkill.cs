using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>현재 바라보는 방향으로 기본 이동 속도와 추가 속도를 합쳐 일정 시간 돌진합니다.</summary>
public sealed class DashSkill : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float dashDuration = .25f;
    [SerializeField] private PlayerMove playerMove;

    private Rigidbody2D body;
    private bool isDashing;

    private void Awake() => body = GetComponent<Rigidbody2D>();

    /// <summary>이미 돌진 중이 아닐 때 돌진 코루틴을 시작합니다.</summary>
    public void Dash()
    {
        if (!isDashing) StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        float endTime = Time.time + dashDuration;
        int direction = playerMove != null ? playerMove.FacingDirection : 1;
        float baseSpeed = playerMove != null ? playerMove.Speed : 0f;

        while (Time.time < endTime)
        {
            body.velocity = new Vector2(direction * (baseSpeed + speed), body.velocity.y);
            yield return new WaitForFixedUpdate();
        }

        isDashing = false;
    }
}
