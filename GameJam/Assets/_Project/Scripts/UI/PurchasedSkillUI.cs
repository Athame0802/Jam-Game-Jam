using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkillData
{
    public string skillId;
    public Sprite icon;
    public KeyCode shortcutKey; // 스킬마다 고정된 단축키
}

public class PurchasedSkillUI : MonoBehaviour
{
    [SerializeField] private RectTransform iconContainer;
    [SerializeField] private Image iconPrefab;

    [SerializeField] private float iconSpacing = 70f;

    private readonly List<SkillData> purchasedSkills = new();
    private readonly Dictionary<string, Image> skillIcons = new();

    public void AddPurchasedSkill(SkillData skill)
    {
        // 중복 구매 방지
        if (skillIcons.ContainsKey(skill.skillId))
            return;

        purchasedSkills.Add(skill);

        Image newIcon = Instantiate(iconPrefab, iconContainer);
        newIcon.sprite = skill.icon;

        RectTransform rect = newIcon.rectTransform;

        // 구매 순서: 0, 1, 2...
        int purchaseIndex = purchasedSkills.Count - 1;

        // 첫 아이콘은 오른쪽, 이후 구매한 아이콘은 왼쪽으로 추가
        rect.anchoredPosition = new Vector2(
            -purchaseIndex * iconSpacing,
            0f
        );

        skillIcons.Add(skill.skillId, newIcon);
    }

    private void Update()
    {
        foreach (SkillData skill in purchasedSkills)
        {
            // 위치와 관계없이 스킬에 지정된 단축키는 고정
            if (Input.GetKeyDown(skill.shortcutKey))
            {
                UseSkill(skill);
            }
        }
    }

    private void UseSkill(SkillData skill)
    {
        Debug.Log($"{skill.skillId} 사용: {skill.shortcutKey}");
    }
}