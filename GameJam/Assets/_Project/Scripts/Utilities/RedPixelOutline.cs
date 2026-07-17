using UnityEngine;

/// <summary>
/// PixelOutline과 동일한 방식으로 스프라이트 외곽선을 만들되,
/// 윤곽선 색상을 항상 불투명한 빨간색으로 유지하는 컴포넌트입니다.
/// </summary>
[AddComponentMenu("Rendering/Red Pixel Outline")]
public sealed class RedPixelOutline : PixelOutline
{
    private static readonly Color RedOutlineColor = new(1f, 0f, 0f, 1f);

    /// <summary>컴포넌트를 추가하거나 초기화할 때 기본 색상을 빨간색으로 설정합니다.</summary>
    private void Reset()
    {
        outlineColor = RedOutlineColor;
    }

    /// <summary>인스펙터에서 값이 바뀌더라도 빨간색 버전의 색상을 유지합니다.</summary>
    private void OnValidate()
    {
        outlineColor = RedOutlineColor;
    }

    protected override void Awake()
    {
        outlineColor = RedOutlineColor;
        base.Awake();
    }
}
