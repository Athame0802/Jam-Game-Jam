using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>플레이어 사망 시 전용 오버레이를 표시하고 잠시 뒤 외궁으로 돌아갑니다.</summary>
public sealed class DeathScreenUI : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.35f;
    [SerializeField, Min(0.1f)] private float displayDuration = 2.2f;
    [SerializeField, Min(0)] private int fallbackLobbySceneIndex = 2;

    [Header("Visual")]
    [SerializeField] private Sprite soulIcon;
    [SerializeField] private Color overlayColor = new Color(0.005f, 0.012f, 0.025f, 0.94f);
    [SerializeField] private Color panelColor = new Color(0.018f, 0.055f, 0.085f, 0.98f);
    [SerializeField] private Color borderColor = new Color(0.88f, 0.53f, 0.16f, 1f);
    [SerializeField] private Color titleColor = new Color(0.72f, 0.92f, 1f, 1f);

    private GameObject canvasRoot;
    private GameObject screenRoot;
    private CanvasGroup screenGroup;
    private Coroutine showRoutine;
    private Font uiFont;

    private void Awake()
    {
        BuildInterface();
        screenRoot.SetActive(false);
    }

    /// <summary>데스 화면을 한 번만 표시합니다.</summary>
    public void Show()
    {
        if (showRoutine != null || screenRoot == null) return;

        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(false);

        screenRoot.SetActive(true);
        screenGroup.alpha = 0f;
        showRoutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            screenGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        screenGroup.alpha = 1f;
        elapsed = 0f;
        while (elapsed < displayDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            bool canSkip = elapsed >= 0.45f;
            bool skipPressed = Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.Return)
                || Input.GetKeyDown(KeyCode.KeypadEnter);

            if (canSkip && skipPressed)
                break;

            yield return null;
        }

        ReturnToLobby();
    }

    private void ReturnToLobby()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(true);

        if (GameManager.Instance != null)
            GameManager.Instance.GoToLobby();
        else if (fallbackLobbySceneIndex >= 0
            && fallbackLobbySceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(fallbackLobbySceneIndex);
    }

    private void BuildInterface()
    {
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        canvasRoot = new GameObject("DeathScreenCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        if (gameObject.scene.IsValid() && canvasRoot.scene != gameObject.scene)
            SceneManager.MoveGameObjectToScene(canvasRoot, gameObject.scene);

        Canvas canvas = canvasRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;

        RectTransform canvasRect = canvasRoot.GetComponent<RectTransform>();
        screenRoot = CreateUiObject("DeathOverlay", canvasRect);
        RectTransform screenRect = screenRoot.GetComponent<RectTransform>();
        Stretch(screenRect);

        Image overlay = screenRoot.AddComponent<Image>();
        overlay.color = overlayColor;
        overlay.raycastTarget = true;

        screenGroup = screenRoot.AddComponent<CanvasGroup>();
        screenGroup.interactable = true;
        screenGroup.blocksRaycasts = true;

        RectTransform panel = CreateUiObject("DeathPanel", screenRect).GetComponent<RectTransform>();
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = new Vector2(760f, 300f);

        Image panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = panelColor;
        panelImage.raycastTarget = false;

        Outline panelOutline = panel.gameObject.AddComponent<Outline>();
        panelOutline.effectColor = borderColor;
        panelOutline.effectDistance = new Vector2(3f, -3f);
        panelOutline.useGraphicAlpha = false;

        CreateLine("TopLine", panel, new Vector2(0f, 128f));
        CreateLine("BottomLine", panel, new Vector2(0f, -128f));
        CreateSoulIcon("LeftSoul", panel, new Vector2(-300f, 30f));
        CreateSoulIcon("RightSoul", panel, new Vector2(300f, 30f));

        Text title = CreateText("Title", panel, "혼이 흩어졌습니다", 52, FontStyle.Bold);
        title.rectTransform.anchoredPosition = new Vector2(0f, 38f);
        title.rectTransform.sizeDelta = new Vector2(590f, 76f);
        title.color = titleColor;

        Outline titleOutline = title.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0f, 0f, 0f, 0.95f);
        titleOutline.effectDistance = new Vector2(2f, -2f);

        Text message = CreateText("Message", panel, "외궁으로 돌아갑니다...", 25, FontStyle.Bold);
        message.rectTransform.anchoredPosition = new Vector2(0f, -35f);
        message.rectTransform.sizeDelta = new Vector2(520f, 42f);
        message.color = new Color(1f, 0.86f, 0.55f, 1f);

        Text skip = CreateText("SkipHint", panel, "SPACE / ENTER   바로 돌아가기", 17, FontStyle.Normal);
        skip.rectTransform.anchoredPosition = new Vector2(0f, -92f);
        skip.rectTransform.sizeDelta = new Vector2(440f, 30f);
        skip.color = new Color(0.72f, 0.77f, 0.82f, 1f);
    }

    private void CreateLine(string objectName, RectTransform parent, Vector2 position)
    {
        RectTransform line = CreateUiObject(objectName, parent).GetComponent<RectTransform>();
        line.anchorMin = line.anchorMax = new Vector2(0.5f, 0.5f);
        line.anchoredPosition = position;
        line.sizeDelta = new Vector2(700f, 3f);
        Image image = line.gameObject.AddComponent<Image>();
        image.color = borderColor;
        image.raycastTarget = false;
    }

    private void CreateSoulIcon(string objectName, RectTransform parent, Vector2 position)
    {
        if (soulIcon == null) return;

        RectTransform icon = CreateUiObject(objectName, parent).GetComponent<RectTransform>();
        icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 0.5f);
        icon.anchoredPosition = position;
        icon.sizeDelta = new Vector2(72f, 72f);
        Image image = icon.gameObject.AddComponent<Image>();
        image.sprite = soulIcon;
        image.color = new Color(0.55f, 0.9f, 1f, 0.9f);
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private Text CreateText(string objectName, RectTransform parent, string value, int size, FontStyle style)
    {
        RectTransform rect = CreateUiObject(objectName, parent).GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        Text text = rect.gameObject.AddComponent<Text>();
        text.font = uiFont;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject CreateUiObject(string objectName, Transform parent)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform));
        child.layer = 5;
        child.transform.SetParent(parent, false);
        return child;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (canvasRoot != null)
            Destroy(canvasRoot);
    }
}
