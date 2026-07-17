using UnityEngine;

/// <summary>PlayerMove의 입력을 지정한 배율로 적용해 함께 움직이는 오브젝트용 컴포넌트입니다.</summary>
public sealed class FollowPlayerMove : MonoBehaviour
{
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private float movementMultiplier = 1f;
    [Tooltip("활성화하면 플레이어 입력의 반대 방향으로 움직입니다.")]
    [SerializeField] private bool reverseDirection;

    private void FixedUpdate()
    {
        if (playerMove == null) return;
        float direction = reverseDirection ? -1f : 1f;
        transform.position += playerMove.MoveInput
            * (playerMove.Speed * movementMultiplier * direction * Time.fixedDeltaTime);
    }
}
