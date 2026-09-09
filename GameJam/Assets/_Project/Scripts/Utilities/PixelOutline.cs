using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class PixelOutline : MonoBehaviour
{
    [SerializeField] protected Color outlineColor = Color.black;
    [SerializeField, Min(1)] private int thickness = 1;
    [SerializeField] private bool includeDiagonals = true;

    private SpriteRenderer source;
    private readonly List<SpriteRenderer> outlines = new();

    private static readonly Vector2Int[] FourDirections =
    {
        new(-1,  0),
        new( 1,  0),
        new( 0, -1),
        new( 0,  1)
    };

    private static readonly Vector2Int[] EightDirections =
    {
        new(-1,  0),
        new( 1,  0),
        new( 0, -1),
        new( 0,  1),
        new(-1, -1),
        new(-1,  1),
        new( 1, -1),
        new( 1,  1)
    };

    protected virtual void Awake()
    {
        source = GetComponent<SpriteRenderer>();
        CreateOutline();
    }

    private void LateUpdate()
    {
        if (source == null)
            return;

        int expectedCount = includeDiagonals ? 8 : 4;

        if (outlines.Count != expectedCount)
            CreateOutline();

        UpdateOutline();
    }

    private void CreateOutline()
    {
        RemoveOutline();

        if (source == null)
            source = GetComponent<SpriteRenderer>();

        Vector2Int[] directions =
            includeDiagonals ? EightDirections : FourDirections;

        foreach (Vector2Int direction in directions)
        {
            GameObject child = new($"Outline_{direction.x}_{direction.y}");
            child.transform.SetParent(transform, false);

            SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
            outlines.Add(renderer);
        }

        UpdateOutline();
    }

    private void UpdateOutline()
    {
        if (source.sprite == null)
            return;

        float pixelSize = 1f / source.sprite.pixelsPerUnit;
        Vector2Int[] directions =
            includeDiagonals ? EightDirections : FourDirections;

        for (int i = 0; i < outlines.Count; i++)
        {
            SpriteRenderer outline = outlines[i];

            outline.sprite = source.sprite;
            outline.color = outlineColor;
            outline.flipX = source.flipX;
            outline.flipY = source.flipY;

            outline.sortingLayerID = source.sortingLayerID;
            outline.sortingOrder = source.sortingOrder - 1;

            outline.maskInteraction = source.maskInteraction;
            outline.enabled = source.enabled;

            Vector2Int direction = directions[i];

            outline.transform.localPosition = new Vector3(
                direction.x * pixelSize * thickness,
                direction.y * pixelSize * thickness,
                0f
            );

            outline.transform.localRotation = Quaternion.identity;
            outline.transform.localScale = Vector3.one;
        }
    }

    private void RemoveOutline()
    {
        foreach (SpriteRenderer outline in outlines)
        {
            if (outline != null)
                Destroy(outline.gameObject);
        }

        outlines.Clear();
    }

    private void OnDestroy()
    {
        RemoveOutline();
    }
}
