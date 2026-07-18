using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>상점 UI 표시, 스킬 판매 상태, 가격 확인, 영혼 포인트 차감과 구매 처리를 담당합니다.</summary>
public sealed class ShopManager : MonoBehaviour
{
    [SerializeField] private int[] skillPrices = new int[5];
    [SerializeField] private GameObject[] soldIndicators = new GameObject[5];
    [SerializeField] private Button[] purchaseButtons = new Button[5];
    [SerializeField] private GameObject shopCanvas;
    [SerializeField] private GameObject basicUICanvas;
    [SerializeField] private GameObject insufficientPointsCanvas;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField, Min(0f)] private float warningDuration = 2f;

    private const string InsufficientPointsMessage = "혼이 부족합니다.";
    private Coroutine insufficientPointsRoutine;
    private Text insufficientPointsText;
    private Font insufficientPointsFont;

    private bool isShopOpen;
    public bool IsShopOpen
    {
        get => isShopOpen;
        set
        {
            if (isShopOpen == value) return;
            isShopOpen = value;
            RefreshUI();
        }
    }

    private void Start()
    {
        PrepareInsufficientPointsUI();
        RefreshUI();
    }
    public void ToggleShop()
    {
        bool opening = !IsShopOpen;
        IsShopOpen = opening;
        if (opening)
            SoundManager.TryPlay(Sound.ShopOpen);
    }

    /// <summary>상점 열림 여부와 구매한 스킬 상태를 Canvas, 버튼, 판매 표시에 반영합니다.</summary>
    public void RefreshUI()
    {
        if (shopCanvas != null)
            shopCanvas.SetActive(isShopOpen);

        if (basicUICanvas != null)
            basicUICanvas.SetActive(!isShopOpen);

        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(!isShopOpen);

        if (!isShopOpen || playerCurrent == null) return;


        int count = System.Enum.GetValues(typeof(Skill)).Length;
        for (int i = 0; i < count; i++)
        {
            bool sold = playerCurrent.IsSkillActive((Skill)i);
            if (i < soldIndicators.Length && soldIndicators[i] != null) soldIndicators[i].SetActive(sold);
            if (i < purchaseButtons.Length && purchaseButtons[i] != null) purchaseButtons[i].interactable = !sold;
        }
    }

    private void OnDisable()
    {
        // 상점이 열린 상태에서 씬이 바뀌거나 오브젝트가 꺼져도 입력 잠금이 남지 않게 합니다.
        if (InputManager.Instance != null)
            InputManager.Instance.SetGameplayInputEnabled(true);

        if (insufficientPointsRoutine != null)
        {
            StopCoroutine(insufficientPointsRoutine);
            insufficientPointsRoutine = null;
        }

        if (insufficientPointsCanvas != null)
            insufficientPointsCanvas.SetActive(false);
    }

    /// <summary>영혼 포인트가 충분하면 선택한 스킬을 구매하고 활성화합니다.</summary>
    public void Purchase(Skill skill)
    {
        if (playerCurrent == null) return;
        int index = (int)skill;
        if (playerCurrent.IsSkillActive(skill)) return;
        if (index < 0 || index >= skillPrices.Length)
        {
            Debug.LogError($"{skill}의 가격이 설정되지 않았습니다.");
            return;
        }

        if (playerCurrent.SoulPoints < skillPrices[index])
        {
            ShowInsufficientPoints();
            return;
        }

        playerCurrent.SoulPoints -= skillPrices[index];
        playerCurrent.SetSkillActive(skill, true);
        SoundManager.TryPlay(Sound.Purchase);
        RefreshUI();
    }

    /// <summary>Unity UI Button에서 정수 인덱스로 구매 메서드를 연결할 때 사용합니다.</summary>
    public void PurchaseByIndex(int skillIndex)
    {
        if (System.Enum.IsDefined(typeof(Skill), skillIndex)) Purchase((Skill)skillIndex);
    }

    private void ShowInsufficientPoints()
    {
        PrepareInsufficientPointsUI();
        if (insufficientPointsCanvas == null) return;

        if (insufficientPointsRoutine != null)
            StopCoroutine(insufficientPointsRoutine);

        insufficientPointsRoutine = StartCoroutine(ShowInsufficientPointsRoutine());
    }

    private IEnumerator ShowInsufficientPointsRoutine()
    {
        if (insufficientPointsCanvas == null) yield break;
        insufficientPointsCanvas.SetActive(true);
        yield return new WaitForSecondsRealtime(warningDuration);
        insufficientPointsCanvas.SetActive(false);
        insufficientPointsRoutine = null;
    }

    /// <summary>씬에서 잘못 저장된 안내 Canvas 크기와 한글 텍스트 표시 설정을 복구합니다.</summary>
    private void PrepareInsufficientPointsUI()
    {
        if (insufficientPointsCanvas == null) return;

        RectTransform canvasRect = insufficientPointsCanvas.transform as RectTransform;
        if (canvasRect != null)
            canvasRect.localScale = Vector3.one;

        if (insufficientPointsText == null)
            insufficientPointsText = insufficientPointsCanvas.GetComponentInChildren<Text>(true);
        if (insufficientPointsText == null) return;

        insufficientPointsText.text = InsufficientPointsMessage;
        insufficientPointsText.fontSize = 28;
        insufficientPointsText.fontStyle = FontStyle.Bold;
        insufficientPointsText.alignment = TextAnchor.MiddleCenter;
        insufficientPointsText.color = new Color(1f, .88f, .55f, 1f);
        insufficientPointsText.raycastTarget = false;
        insufficientPointsText.resizeTextForBestFit = true;
        insufficientPointsText.resizeTextMinSize = 20;
        insufficientPointsText.resizeTextMaxSize = 28;

        if (insufficientPointsFont == null)
        {
            insufficientPointsFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Arial Unicode MS" },
                28);
        }
        if (insufficientPointsFont != null)
            insufficientPointsText.font = insufficientPointsFont;

        RectTransform textRect = insufficientPointsText.rectTransform;
        textRect.localScale = Vector3.one;
        textRect.anchorMin = new Vector2(.5f, 0f);
        textRect.anchorMax = new Vector2(.5f, 0f);
        textRect.pivot = new Vector2(.5f, 0f);
        textRect.anchoredPosition = new Vector2(0f, 110f);
        textRect.sizeDelta = new Vector2(640f, 64f);

        Outline outline = insufficientPointsText.GetComponent<Outline>();
        if (outline == null)
            outline = insufficientPointsText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, .9f);
        outline.effectDistance = new Vector2(2f, -2f);
    }
}
