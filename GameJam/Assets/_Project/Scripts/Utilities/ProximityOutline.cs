using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ProximityOutline : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Outline")]
    [Min(0f)]
    [SerializeField] private float activationDistance = 2.5f;

    [Min(0f)]
    [SerializeField] private float outlineSize = 1f;

    [SerializeField] private Color outlineColor = Color.white;

    [Tooltip("윤곽선이 서서히 나타나는 속도입니다.")]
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
    }

    private void Update()
    { 
        if (player == null)
            return;

        float sqrDistance = (player.position - transform.position).sqrMagnitude;
        float targetAmount =
            sqrDistance <= activationDistance * activationDistance ? 1f : 0f;

        currentOutlineAmount = Mathf.MoveTowards(
            currentOutlineAmount,
            targetAmount,
            fadeSpeed * Time.deltaTime
        );

        ApplyOutline();
    }

    private void ApplyOutline()
    {
        spriteRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetFloat(OutlineEnabledId, currentOutlineAmount);
        propertyBlock.SetFloat(OutlineSizeId, outlineSize);
        propertyBlock.SetColor(OutlineColorId, outlineColor);

        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}