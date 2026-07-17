using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
/// <summary>현재 바라보는 방향으로 기본 이동 속도와 추가 속도를 합쳐 일정 시간 돌진합니다.</summary>
public class DashSkill : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float dashDuration = .25f;
    [SerializeField] private PlayerMove playerMove;

    private Rigidbody2D body;
    /// <summary>현재 대시가 진행 중인지 나타냅니다. 파생 스킬에서 중복 실행 방지에 사용합니다.</summary>
    protected bool IsDashing { get; private set; }

    private void Awake() => body = GetComponent<Rigidbody2D>();

    /// <summary>이미 돌진 중이 아닐 때 돌진 코루틴을 시작합니다.</summary>
    public virtual void Dash()
    {
        if (!IsDashing) StartCoroutine(DashRoutine());
    }

    /// <summary>대시가 끝날 때까지 기다릴 수 있도록 파생 클래스에 공개된 대시 코루틴입니다.</summary>
    protected IEnumerator DashRoutine()
    {
        IsDashing = true;
        float endTime = Time.time + dashDuration;
        int direction = playerMove != null ? playerMove.FacingDirection : 1;
        float baseSpeed = playerMove != null ? playerMove.Speed : 0f;

        while (Time.time < endTime)
        {
            body.velocity = new Vector2(direction * (baseSpeed + speed), body.velocity.y);
            yield return new WaitForFixedUpdate();
        }

        IsDashing = false;
    }
}
