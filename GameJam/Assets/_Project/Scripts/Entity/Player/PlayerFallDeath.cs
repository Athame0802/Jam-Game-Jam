using UnityEngine;

/// <summary>플레이어가 카메라 화면 아래로 충분히 떨어지면 낙사 처리합니다.</summary>
[RequireComponent(typeof(PlayerHealth))]
public sealed class PlayerFallDeath : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField, Min(0f)] private float distanceBelowView = 1.75f;
    [SerializeField] private float fallbackDeathY = -30f;

    private Camera gameplayCamera;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    private void LateUpdate()
    {
        if (playerHealth == null || playerHealth.IsDead) return;

        if (gameplayCamera == null)
            gameplayCamera = Camera.main;

        float deathY = fallbackDeathY;
        if (gameplayCamera != null)
        {
            float depth = Mathf.Abs(gameplayCamera.transform.position.z - transform.position.z);
            Vector3 bottomCenter = gameplayCamera.ViewportToWorldPoint(new Vector3(0.5f, 0f, depth));
            deathY = bottomCenter.y - distanceBelowView;
        }

        if (transform.position.y <= deathY)
            playerHealth.Kill();
    }
}
