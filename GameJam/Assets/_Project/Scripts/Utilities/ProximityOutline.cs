using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ProximityOutline : MonoBehaviour
{
    [Header("Player")]
    [Tooltip("플레이어의 Transform")]
    [SerializeField] private Transform player;

    [Tooltip("플레이어의 Collider2D")]
    [SerializeField] private Collider2D playerCollider;

    [Header("Detection Area")]
    [Tooltip("상점 앞에 배치한 감지용 Collider2D")]
    [SerializeField] private Collider2D detectionCollider;

    [Header("Outline")]
    [Tooltip("두 콜라이더 사이의 아웃라인 발동 거리")]
    [Min(0f)]
    [SerializeField] private float activationDistance = 0f;

    [Min(0f)]
    [SerializeField] private float outlineSize = 1f;

    [SerializeField] private Color outlineColor = Color.white;

    [Tooltip("윤곽선이 나타나고 사라지는 속도")]
    [Min(0f)]
    [SerializeField] private float fadeSpeed = 10f;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float currentOutlineAmount;

    private static readonly int OutlineEnabledId =
        Shader.PropertyToID("_OutlineEnabled");

    private static readonly int OutlineSizeId =
        Shader.PropertyToID("_OutlineSize");

    private static readonly int OutlineColorId =
        Shader.PropertyToID("_OutlineColor");

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();

        FindPlayerCollider();

        currentOutlineAmount = 0f;
        ApplyOutline();
    }

    private void Update()
    {
        if (playerCollider == null)
            FindPlayerCollider();

        bool isNearby = CheckPlayerDistance();
        float targetAmount = isNearby ? 1f : 0f;

        currentOutlineAmount = Mathf.MoveTowards(
            currentOutlineAmount,
            targetAmount,
            fadeSpeed * Time.deltaTime
        );

        ApplyOutline();
    }

    private void FindPlayerCollider()
    {
        if (player == null)
        {
            PlayerMove playerMove = FindObjectOfType<PlayerMove>();
            if (playerMove != null)
                player = playerMove.transform;
        }

        if (player == null)
            return;

        playerCollider = player.GetComponent<Collider2D>();

        // 플레이어 Collider가 자식에 있는 경우
        if (playerCollider == null)
            playerCollider = player.GetComponentInChildren<Collider2D>();
    }

    private bool CheckPlayerDistance()
    {
        if (detectionCollider == null || playerCollider == null)
            return false;

        if (!detectionCollider.enabled || !playerCollider.enabled)
            return false;

        ColliderDistance2D result =
            detectionCollider.Distance(playerCollider);

        // Collider가 겹치거나 표면 사이의 거리가 설정값 이내면 활성화
        return result.isOverlapped ||
               result.distance <= activationDistance;
    }

    private void ApplyOutline()
    {
        if (spriteRenderer == null || propertyBlock == null)
            return;

        spriteRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetFloat(
            OutlineEnabledId,
            currentOutlineAmount
        );

        propertyBlock.SetFloat(
            OutlineSizeId,
            outlineSize
        );

        propertyBlock.SetColor(
            OutlineColorId,
            outlineColor
        );

        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        if (spriteRenderer == null || propertyBlock == null)
            return;

        currentOutlineAmount = 0f;
        ApplyOutline();
    }
}
