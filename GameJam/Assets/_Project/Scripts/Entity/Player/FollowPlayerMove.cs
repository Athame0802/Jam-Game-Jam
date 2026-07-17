using UnityEngine;

/// <summary>PlayerMove의 입력을 지정한 배율로 적용해 함께 움직이는 오브젝트용 컴포넌트입니다.</summary>
public sealed class FollowPlayerMove : MonoBehaviour
{
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private float movementMultiplier = 1f;

    private void FixedUpdate()
    {
        if (playerMove == null) return;
        transform.position += playerMove.MoveInput * (playerMove.Speed * movementMultiplier * Time.fixedDeltaTime);
    }
}
