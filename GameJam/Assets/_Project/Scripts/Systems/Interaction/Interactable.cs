using UnityEngine;
using UnityEngine.Events;

/// <summary>플레이어가 범위 안에 있을 때 안내 스프라이트를 표시하고 F키로 UnityEvent를 실행합니다.</summary>
public sealed class Interactable : MonoBehaviour
{
    [Header("감지 설정")]
    [SerializeField, Min(0f)] private float detectionRange = 2f;
    [SerializeField] private Vector2 detectionOffset;
    [Tooltip("안내 스프라이트를 활성화할 대상 레이어를 선택합니다.")]
    [SerializeField] private LayerMask detectionLayer;

    [Header("안내 스프라이트")]
    [SerializeField] private Sprite interactionSprite;
    [SerializeField] private Vector3 spritePosition;
    [SerializeField] private int spriteSortingOrder = 15;
    [Tooltip("안내 스프라이트의 가로 및 세로 배율입니다.")]
    [SerializeField] private Vector2 spriteSize = Vector2.one;

    [Header("상호작용 이벤트")]
    [SerializeField] private UnityEvent onInteract;

    private SpriteRenderer promptRenderer;
    private bool targetInRange;

    /// <summary>지정 위치에 상호작용 안내용 SpriteRenderer를 생성합니다.</summary>
    private void Awake()
    {
        GameObject prompt = new GameObject("Interaction Prompt");
        prompt.transform.SetParent(transform, false);
        prompt.transform.localPosition = spritePosition;
        prompt.transform.localScale = new Vector3(spriteSize.x, spriteSize.y, 1f);
        promptRenderer = prompt.AddComponent<SpriteRenderer>();
        promptRenderer.sprite = interactionSprite;
        promptRenderer.sortingOrder = spriteSortingOrder;
        promptRenderer.enabled = false;
    }

    private void Update()
    {
        Vector2 center = (Vector2)transform.position + detectionOffset;
        targetInRange = Physics2D.OverlapCircle(center, detectionRange, detectionLayer) != null;

        if (promptRenderer != null)
            promptRenderer.enabled = targetInRange;

        if (targetInRange && Input.GetKeyDown(KeyCode.E))
            onInteract?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = transform.position + (Vector3)detectionOffset;
        Gizmos.DrawWireSphere(center, detectionRange);
    }
}
