using UnityEngine;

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
