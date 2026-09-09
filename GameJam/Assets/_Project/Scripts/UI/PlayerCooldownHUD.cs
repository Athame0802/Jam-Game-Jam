using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 기본 공격과 회피, 구매한 스킬을 화면 오른쪽 아래에 표시합니다.
/// 쿨타임 중에는 아이콘을 덮은 회색 영역이 남은 시간에 맞춰 아래로 줄어듭니다.
/// </summary>
public sealed class PlayerCooldownHUD : MonoBehaviour
{
    private sealed class Slot
    {
        public GameObject Root;
        public RectTransform CooldownOverlay;
        public Text CooldownText;
        public Func<float> Remaining;
        public Func<float> Duration;
        public bool AlwaysVisible;
        public bool IsPassive;
        public Skill Skill;
        public Outline Border;
        public Outline PassiveGlow;
    }

    [Header("References")]
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private DashSkill dashSkill;
    [SerializeField] private HeadbuttSkill headbuttSkill;

    [Header("Icons")]
    [SerializeField] private Sprite basicAttackIcon;
    [SerializeField] private Sprite evadeIcon;
    [SerializeField] private Sprite[] skillIcons = new Sprite[5];

    [Header("Layout")]
    [SerializeField, Min(48f)] private float slotSize = 90f;
    [SerializeField, Min(0f)] private float slotSpacing = 11f;
    [SerializeField, Range(.55f, 1f)] private float passiveSlotScale = .74f;
    [SerializeField, Min(0f)] private float passiveRowSpacing = 14f;
    [SerializeField] private Color slotColor = new Color(0.025f, 0.06f, 0.09f, 0.96f);
    [SerializeField] private Color borderColor = new Color(0.9f, 0.58f, 0.16f, 1f);
    [SerializeField] private Color cooldownColor = new Color(0.16f, 0.18f, 0.2f, 0.78f);
    [SerializeField] private Color passiveGlowColor = new Color(0.62f, 0.94f, 1f, 1f);
    [SerializeField, Min(0.1f)] private float passiveSparkleSpeed = 1.2f;

    private readonly List<Slot> slots = new List<Slot>();
    private RectTransform rootRect;
    private Font uiFont;
    private float nextReferenceSearchTime;

    private void Awake()
    {
        rootRect = transform as RectTransform;
        FindPlayerReferences();
        BuildSlots();
        RefreshVisibility();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged += OnSkillActiveChanged;

        FindPlayerReferences();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (playerCurrent != null)
            playerCurrent.OnSkillActiveChanged -= OnSkillActiveChanged;
    }

    private void Update()
    {
        if ((playerAttack == null || dashSkill == null || headbuttSkill == null)
            && Time.unscaledTime >= nextReferenceSearchTime)
        {
            nextReferenceSearchTime = Time.unscaledTime + .5f;
            FindPlayerReferences();
        }

        for (int i = 0; i < slots.Count; i++)
        {
            RefreshCooldown(slots[i]);
            RefreshPassiveGlow(slots[i]);
        }
    }

    private void FindPlayerReferences()
    {
        if (playerAttack == null)
            playerAttack = FindObjectOfType<PlayerAttack>();

        if (headbuttSkill == null)
            headbuttSkill = FindObjectOfType<HeadbuttSkill>();

        if (dashSkill != null && dashSkill.GetType() == typeof(DashSkill)) return;

        dashSkill = null;
        DashSkill[] candidates = FindObjectsOfType<DashSkill>();
        for (int i = 0; i < candidates.Length; i++)
        {
            if (candidates[i].GetType() != typeof(DashSkill)) continue;
            dashSkill = candidates[i];
            break;
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerAttack = null;
        dashSkill = null;
        headbuttSkill = null;
        nextReferenceSearchTime = 0f;
        FindPlayerReferences();
    }

    private void BuildSlots()
    {
        if (rootRect == null || slots.Count > 0) return;

        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        slots.Add(CreateSlot(
            "BasicAttack", "기본 공격", "LMB", basicAttackIcon, true, default(Skill),
            () => playerAttack != null ? playerAttack.AttackCooldownRemaining : 0f,
            () => playerAttack != null ? playerAttack.AttackCooldownDuration : 0f));

        slots.Add(CreateSlot(
            "Evade", "회피", "F", evadeIcon, true, default(Skill),
            () => playerAttack != null ? playerAttack.EvadeCooldownRemaining : 0f,
            () => playerAttack != null ? playerAttack.EvadeCooldownDuration : 0f));

        for (int i = 0; i < 5; i++)
        {
            Skill skill = (Skill)i;
            Sprite icon = skillIcons != null && i < skillIcons.Length ? skillIcons[i] : null;
            slots.Add(CreateSkillSlot(skill, icon));
        }
    }

    private Slot CreateSkillSlot(Skill skill, Sprite icon)
    {
        switch (skill)
        {
            case Skill.DokkebiJump:
                return MarkAsPassive(CreateSlot(
                    "DokkebiJump", "도깨비 뜀", string.Empty, icon, false, skill,
                    () => 0f, () => 0f));
            case Skill.Dash:
                return CreateSlot("Dash", "넋 건너기", "SHIFT", icon, false, skill,
                    () => dashSkill != null ? dashSkill.DashCooldownRemaining : 0f,
                    () => dashSkill != null ? dashSkill.DashCooldownDuration : 0f);
            case Skill.HeadButt:
                return CreateSlot("HeadButt", "장승 박치기", "R", icon, false, skill,
                    () => headbuttSkill != null ? headbuttSkill.HeadbuttCooldownRemaining : 0f,
                    () => headbuttSkill != null ? headbuttSkill.HeadbuttCooldownDuration : 0f);
            case Skill.DokkebiFire:
                return MarkAsPassive(CreateSlot(
                    "DokkebiFire", "도깨비불", string.Empty, icon, false, skill,
                    () => 0f, () => 0f));
            case Skill.Amulet:
                return MarkAsPassive(CreateSlot(
                    "Amulet", "살풀이 부적", string.Empty, icon, false, skill,
                    () => 0f, () => 0f));
            default:
                throw new ArgumentOutOfRangeException(nameof(skill), skill, null);
        }
    }

    private Slot CreateSlot(
        string objectName,
        string displayName,
        string keyLabel,
        Sprite icon,
        bool alwaysVisible,
        Skill skill,
        Func<float> remaining,
        Func<float> duration)
    {
        GameObject slotObject = CreateUiObject(objectName, rootRect);
        RectTransform slotRect = slotObject.GetComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(1f, .5f);
        slotRect.anchorMax = new Vector2(1f, .5f);
        slotRect.pivot = new Vector2(.5f, .5f);
        slotRect.sizeDelta = new Vector2(slotSize, slotSize + 20f);

        Image background = slotObject.AddComponent<Image>();
        background.color = slotColor;
        background.raycastTarget = false;

        Outline outline = slotObject.AddComponent<Outline>();
        outline.effectColor = borderColor;
        outline.effectDistance = new Vector2(2f, -2f);
        outline.useGraphicAlpha = false;

        Outline passiveGlow = slotObject.AddComponent<Outline>();
        passiveGlow.effectColor = new Color(passiveGlowColor.r, passiveGlowColor.g, passiveGlowColor.b, 0f);
        passiveGlow.effectDistance = new Vector2(2.5f, -2.5f);
        passiveGlow.useGraphicAlpha = false;
        passiveGlow.enabled = false;

        GameObject iconObject = CreateUiObject("Icon", slotRect);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(.5f, 1f);
        iconRect.anchorMax = new Vector2(.5f, 1f);
        iconRect.pivot = new Vector2(.5f, 1f);
        iconRect.anchoredPosition = new Vector2(0f, -6f);
        iconRect.sizeDelta = new Vector2(slotSize - 12f, slotSize - 12f);

        Image iconImage = iconObject.AddComponent<Image>();
        iconImage.sprite = icon;
        iconImage.color = icon != null ? Color.white : new Color(.18f, .35f, .42f, 1f);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        GameObject overlayObject = CreateUiObject("CooldownOverlay", iconRect);
        RectTransform overlayRect = overlayObject.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.pivot = new Vector2(.5f, 0f);
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImage = overlayObject.AddComponent<Image>();
        overlayImage.color = cooldownColor;
        overlayImage.raycastTarget = false;

        Text cooldownText = CreateText("CooldownSeconds", iconRect, string.Empty, 34, FontStyle.Bold);
        cooldownText.alignment = TextAnchor.MiddleCenter;
        cooldownText.color = Color.white;
        cooldownText.resizeTextForBestFit = true;
        cooldownText.resizeTextMinSize = 20;
        cooldownText.resizeTextMaxSize = 34;
        Outline textOutline = cooldownText.gameObject.AddComponent<Outline>();
        textOutline.effectColor = new Color(0f, 0f, 0f, .9f);
        textOutline.effectDistance = new Vector2(1.5f, -1.5f);

        Text nameText = CreateText("Name", slotRect, displayName, 15, FontStyle.Bold);
        RectTransform nameRect = nameText.rectTransform;
        nameRect.anchorMin = new Vector2(0f, 0f);
        nameRect.anchorMax = new Vector2(1f, 0f);
        nameRect.pivot = new Vector2(.5f, 0f);
        nameRect.anchoredPosition = new Vector2(0f, 2f);
        nameRect.sizeDelta = new Vector2(-4f, 18f);
        nameText.alignment = TextAnchor.MiddleCenter;
        nameText.color = new Color(1f, .88f, .56f, 1f);
        nameText.resizeTextForBestFit = true;
        nameText.resizeTextMinSize = 10;
        nameText.resizeTextMaxSize = 15;

        if (!string.IsNullOrWhiteSpace(keyLabel))
        {
            Text keyText = CreateText("Key", slotRect, keyLabel, 14, FontStyle.Bold);
            RectTransform keyRect = keyText.rectTransform;
            keyRect.anchorMin = new Vector2(1f, 1f);
            keyRect.anchorMax = new Vector2(1f, 1f);
            keyRect.pivot = new Vector2(1f, 1f);
            keyRect.anchoredPosition = new Vector2(-3f, -3f);
            keyRect.sizeDelta = new Vector2(Mathf.Max(24f, keyLabel.Length * 9f), 18f);
            keyText.alignment = TextAnchor.MiddleCenter;
            keyText.color = Color.white;
            Shadow keyShadow = keyText.gameObject.AddComponent<Shadow>();
            keyShadow.effectColor = new Color(0f, 0f, 0f, .95f);
        }

        return new Slot
        {
            Root = slotObject,
            CooldownOverlay = overlayRect,
            CooldownText = cooldownText,
            Remaining = remaining,
            Duration = duration,
            AlwaysVisible = alwaysVisible,
            Skill = skill,
            Border = outline,
            PassiveGlow = passiveGlow
        };
    }

    private static Slot MarkAsPassive(Slot slot)
    {
        slot.IsPassive = true;
        if (slot.PassiveGlow != null)
            slot.PassiveGlow.enabled = true;
        return slot;
    }

    private Text CreateText(string objectName, RectTransform parent, string value, int fontSize, FontStyle style)
    {
        GameObject textObject = CreateUiObject(objectName, parent);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = textObject.AddComponent<Text>();
        text.font = uiFont;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject CreateUiObject(string objectName, Transform parent)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform));
        child.layer = parent.gameObject.layer;
        child.transform.SetParent(parent, false);
        return child;
    }

    private void RefreshCooldown(Slot slot)
    {
        if (!slot.Root.activeSelf) return;

        float remaining = Mathf.Max(0f, slot.Remaining != null ? slot.Remaining() : 0f);
        float duration = Mathf.Max(0f, slot.Duration != null ? slot.Duration() : 0f);
        bool coolingDown = remaining > .01f && duration > .01f;

        slot.CooldownOverlay.gameObject.SetActive(coolingDown);
        slot.CooldownText.gameObject.SetActive(coolingDown);
        if (!coolingDown) return;

        float ratio = Mathf.Clamp01(remaining / duration);
        slot.CooldownOverlay.anchorMin = Vector2.zero;
        slot.CooldownOverlay.anchorMax = new Vector2(1f, ratio);
        slot.CooldownOverlay.offsetMin = Vector2.zero;
        slot.CooldownOverlay.offsetMax = Vector2.zero;
        slot.CooldownText.text = remaining < 1f
            ? remaining.ToString("0.0")
            : Mathf.CeilToInt(remaining).ToString();
    }

    private void RefreshPassiveGlow(Slot slot)
    {
        if (!slot.IsPassive || !slot.Root.activeSelf || slot.Border == null) return;

        float wave = (Mathf.Sin(Time.unscaledTime * passiveSparkleSpeed * Mathf.PI) + 1f) * .5f;
        float sparkle = Mathf.Lerp(.08f, .22f, wave);
        slot.Border.effectColor = Color.Lerp(borderColor, passiveGlowColor, sparkle);

        if (slot.PassiveGlow == null) return;
        Color glow = passiveGlowColor;
        glow.a = Mathf.Lerp(.03f, .16f, wave);
        slot.PassiveGlow.effectColor = glow;
    }

    private void OnSkillActiveChanged(Skill skill, bool active)
    {
        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        int activeIndex = 0;
        int passiveIndex = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            Slot slot = slots[i];
            bool visible = slot.AlwaysVisible
                || (playerCurrent != null && playerCurrent.IsSkillActive(slot.Skill));
            slot.Root.SetActive(visible);
            if (!visible) continue;

            RectTransform rect = slot.Root.transform as RectTransform;
            if (slot.IsPassive)
            {
                float passiveWidth = slotSize * passiveSlotScale;
                float activeHeight = slotSize + 20f;
                float passiveHeight = activeHeight * passiveSlotScale;
                float passiveY = (activeHeight + passiveHeight) * .5f + passiveRowSpacing;

                rect.localScale = new Vector3(passiveSlotScale, passiveSlotScale, 1f);
                rect.anchoredPosition = new Vector2(
                    -passiveWidth * .5f - passiveIndex * (passiveWidth + slotSpacing * .75f),
                    passiveY);
                passiveIndex++;
                continue;
            }

            rect.localScale = Vector3.one;
            rect.anchoredPosition = new Vector2(
                -slotSize * .5f - activeIndex * (slotSize + slotSpacing),
                0f);
            activeIndex++;
        }
    }
}
