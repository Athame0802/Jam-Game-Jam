using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class DashSkill : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float dashDuration = .25f;
    [SerializeField] private PlayerMove playerMove;

    private Rigidbody2D body;
    private bool isDashing;

    private void Awake() => body = GetComponent<Rigidbody2D>();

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
