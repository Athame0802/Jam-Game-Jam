using System.Collections.Generic;
using UnityEngine;

public sealed class DamagePopup : MonoBehaviour
{
    private static readonly Color NormalDamageColor = new Color(1f, .86f, .12f, 1f);
    private static readonly Color DokkebiFireDamageColor = new Color(1f, .2f, .16f, 1f);
    private static readonly Color EvadeDamageColor = new Color(.22f, .88f, 1f, 1f);
    private static readonly Color CombinedDamageColor = new Color(.75f, .32f, 1f, 1f);
    private static readonly Dictionary<int, Sprite> SpriteCache = new Dictionary<int, Sprite>();

    private static readonly string[][] DigitPatterns =
    {
        new[] { "01110", "10001", "10011", "10101", "11001", "10001", "01110" },
        new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" },
        new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" },
        new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" },
        new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" },
        new[] { "11111", "10000", "10000", "11110", "00001", "00001", "11110" },
        new[] { "01110", "10000", "10000", "11110", "10001", "10001", "01110" },
        new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" },
        new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" },
        new[] { "01110", "10001", "10001", "01111", "00001", "00001", "01110" }
    };

    private const float Lifetime = .8f;
    private const float Gravity = 3.2f;
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 7;
    private const int GlyphSpacing = 1;
    private const int TextureBorder = 2;
    private const float PixelsPerUnit = 16f;

    private SpriteRenderer valueRenderer;
    private Color mainColor;
    private Vector2 velocity;
    private float angularVelocity;
    private float age;

    public static void Show(Vector3 worldPosition, int damage)
    {
        Show(worldPosition, damage, DamagePopupType.Normal);
    }

    public static void Show(Vector3 worldPosition, int damage, DamagePopupType popupType)
    {
        Color color;
        switch (popupType)
        {
            case DamagePopupType.DokkebiFire:
                color = DokkebiFireDamageColor;
                break;
            case DamagePopupType.Evade:
                color = EvadeDamageColor;
                break;
            case DamagePopupType.DokkebiFireAndEvade:
                color = CombinedDamageColor;
                break;
            default:
                color = NormalDamageColor;
                break;
        }

        Show(worldPosition, damage, color);
    }

    public static void Show(Vector3 worldPosition, int damage, Color color)
    {
        if (damage <= 0) return;

        GameObject popupObject = new GameObject("DamagePopup");
        popupObject.transform.position = worldPosition
            + Vector3.up * 1.05f
            + Vector3.right * Random.Range(-.1f, .1f)
            + Vector3.back * .1f;

        DamagePopup popup = popupObject.AddComponent<DamagePopup>();
        popup.Initialize(damage, color);
    }

    private void Initialize(int damage, Color color)
    {
        mainColor = color;
        velocity = new Vector2(Random.Range(-.3f, .3f), Random.Range(1.7f, 2.05f));
        angularVelocity = Random.Range(-14f, 14f);

        valueRenderer = gameObject.AddComponent<SpriteRenderer>();
        valueRenderer.sprite = GetOrCreateSprite(damage);
        valueRenderer.color = Color.white;
        valueRenderer.sortingOrder = 32000;
        transform.localScale = Vector3.one * .45f;
        transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-7f, 7f));
    }

    private static Sprite GetOrCreateSprite(int damage)
    {
        if (SpriteCache.TryGetValue(damage, out Sprite cachedSprite)) return cachedSprite;

        string value = damage.ToString();
        int contentWidth = value.Length * GlyphWidth + (value.Length - 1) * GlyphSpacing;
        int textureWidth = contentWidth + TextureBorder * 2;
        int textureHeight = GlyphHeight + TextureBorder * 2;
        bool[,] fillMap = new bool[textureWidth, textureHeight];
        bool[,] outlineMap = new bool[textureWidth, textureHeight];
        bool[,] shadowMap = new bool[textureWidth, textureHeight];

        for (int digitIndex = 0; digitIndex < value.Length; digitIndex++)
        {
            int digit = value[digitIndex] - '0';
            string[] pattern = DigitPatterns[digit];
            int startX = TextureBorder + digitIndex * (GlyphWidth + GlyphSpacing);

            for (int row = 0; row < GlyphHeight; row++)
            {
                for (int column = 0; column < GlyphWidth; column++)
                {
                    if (pattern[row][column] != '1') continue;
                    int x = startX + column;
                    int y = TextureBorder + GlyphHeight - 1 - row;
                    fillMap[x, y] = true;
                }
            }
        }

        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                if (!fillMap[x, y]) continue;

                for (int offsetY = -1; offsetY <= 1; offsetY++)
                {
                    for (int offsetX = -1; offsetX <= 1; offsetX++)
                    {
                        int outlineX = x + offsetX;
                        int outlineY = y + offsetY;
                        if (IsInside(outlineX, outlineY, textureWidth, textureHeight)
                            && !fillMap[outlineX, outlineY])
                            outlineMap[outlineX, outlineY] = true;
                    }
                }
            }
        }

        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                if (!fillMap[x, y] && !outlineMap[x, y]) continue;
                int shadowX = x + 1;
                int shadowY = y - 1;
                if (IsInside(shadowX, shadowY, textureWidth, textureHeight)
                    && !fillMap[shadowX, shadowY]
                    && !outlineMap[shadowX, shadowY])
                    shadowMap[shadowX, shadowY] = true;
            }
        }

        Texture2D texture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false)
        {
            name = $"Damage_{damage}",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color32[] pixels = new Color32[textureWidth * textureHeight];
        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                Color32 pixel = new Color32(0, 0, 0, 0);
                if (shadowMap[x, y]) pixel = new Color32(45, 8, 12, 185);
                if (outlineMap[x, y]) pixel = new Color32(18, 7, 10, 255);
                if (fillMap[x, y])
                {
                    float heightRatio = Mathf.InverseLerp(TextureBorder, textureHeight - TextureBorder - 1, y);
                    byte brightness = (byte)Mathf.RoundToInt(Mathf.Lerp(190f, 255f, heightRatio));
                    pixel = new Color32(brightness, brightness, brightness, 255);
                }

                pixels[y * textureWidth + x] = pixel;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, textureWidth, textureHeight),
            new Vector2(.5f, .5f),
            PixelsPerUnit,
            0,
            SpriteMeshType.FullRect);
        sprite.name = $"Damage_{damage}";
        sprite.hideFlags = HideFlags.HideAndDontSave;
        SpriteCache.Add(damage, sprite);
        return sprite;
    }

    private static bool IsInside(int x, int y, int width, int height)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float progress = Mathf.Clamp01(age / Lifetime);

        velocity.y -= Gravity * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0f, 0f, angularVelocity * Time.deltaTime);
        angularVelocity = Mathf.Lerp(angularVelocity, 0f, Time.deltaTime * 5f);

        float scale;
        if (progress < .1f)
            scale = Mathf.Lerp(.45f, 1.4f, progress / .1f);
        else if (progress < .28f)
            scale = Mathf.Lerp(1.4f, 1f, (progress - .1f) / .18f);
        else
            scale = Mathf.Lerp(1f, .88f, (progress - .28f) / .72f);
        transform.localScale = Vector3.one * scale;

        float colorBlend = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / .18f));
        Color displayColor = Color.Lerp(Color.white, mainColor, colorBlend);
        displayColor.a = 1f - Mathf.SmoothStep(.58f, 1f, progress);
        valueRenderer.color = displayColor;

        if (age >= Lifetime) Destroy(gameObject);
    }
}
