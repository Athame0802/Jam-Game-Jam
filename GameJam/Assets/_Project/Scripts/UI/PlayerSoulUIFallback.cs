using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 씬에 기존 PlayerSoulUI가 없을 때만 공통 HUD에 간단한 혼 보유량 표시를 생성합니다.
/// 씬별 UI가 준비된 곳에서는 중복 표시하지 않습니다.
/// </summary>
public sealed class PlayerSoulUIFallback : MonoBehaviour
{
    [SerializeField] private PlayerCurrent playerCurrent;

    private Text soulText;

    private void Start()
    {
        if (FindObjectOfType<PlayerSoulUI>() != null)
        {
            enabled = false;
            return;
        }

        if (playerCurrent == null)
        {
            PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
            if (playerAttack != null)
                playerCurrent = playerAttack.CurrentData;
        }

        if (playerCurrent == null)
        {
            Debug.LogWarning($"{name}: PlayerCurrent를 찾지 못해 혼 UI 대체 표시를 만들 수 없습니다.", this);
            enabled = false;
            return;
        }

        BuildInterface();
        playerCurrent.OnSoulPointChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (playerCurrent != null)
            playerCurrent.OnSoulPointChanged -= Refresh;
    }

    private void BuildInterface()
    {
        GameObject panelObject = new GameObject(
            "FallbackSoulCounter",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Outline));
        panelObject.layer = gameObject.layer;
        panelObject.transform.SetParent(transform, false);

        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.one;
        panelRect.anchorMax = Vector2.one;
        panelRect.pivot = Vector2.one;
        panelRect.anchoredPosition = new Vector2(-42f, -34f);
        panelRect.sizeDelta = new Vector2(180f, 48f);

        Image panel = panelObject.GetComponent<Image>();
        panel.color = new Color(.015f, .05f, .075f, .92f);
        panel.raycastTarget = false;

        Outline panelOutline = panelObject.GetComponent<Outline>();
        panelOutline.effectColor = new Color(.88f, .53f, .16f, 1f);
        panelOutline.effectDistance = new Vector2(2f, -2f);
        panelOutline.useGraphicAlpha = false;

        GameObject textObject = new GameObject(
            "SoulValue",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text),
            typeof(Outline));
        textObject.layer = gameObject.layer;
        textObject.transform.SetParent(panelRect, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10f, 4f);
        textRect.offsetMax = new Vector2(-10f, -4f);

        soulText = textObject.GetComponent<Text>();
        soulText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        soulText.fontSize = 23;
        soulText.fontStyle = FontStyle.Bold;
        soulText.alignment = TextAnchor.MiddleCenter;
        soulText.color = new Color(.55f, .92f, 1f, 1f);
        soulText.raycastTarget = false;

        Outline textOutline = textObject.GetComponent<Outline>();
        textOutline.effectColor = new Color(0f, 0f, 0f, .9f);
        textOutline.effectDistance = new Vector2(1f, -1f);
    }

    private void Refresh()
    {
        if (soulText != null && playerCurrent != null)
            soulText.text = $"혼  {playerCurrent.SoulPoints:N0}";
    }
}
