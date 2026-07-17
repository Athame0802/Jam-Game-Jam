using UnityEngine;

public class AfterimageGhost : MonoBehaviour
{
    [SerializeField] float lifetime = 0.3f;

    SpriteRenderer spriteRenderer;
    float elapsed;
    Color startColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
        Sprite sprite,
        Vector3 position,
        Quaternion rotation,
        Vector3 scale,
        Color color,
        int sortingLayerID,
        int sortingOrder,
        bool flipX,
        bool flipY)
    {
        transform.SetPositionAndRotation(position, rotation);
        transform.localScale = scale;

        spriteRenderer.sprite = sprite;
        spriteRenderer.color = color;
        spriteRenderer.sortingLayerID = sortingLayerID;
        spriteRenderer.sortingOrder = sortingOrder;
        spriteRenderer.flipX = flipX;
        spriteRenderer.flipY = flipY;

        startColor = color;
        elapsed = 0f;
        gameObject.SetActive(true);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / lifetime);

        Color color = startColor;
        color.a = Mathf.Lerp(startColor.a, 0f, t);
        spriteRenderer.color = color;

        if (t >= 1f)
            Destroy(gameObject);
    }
}