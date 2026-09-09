using UnityEngine;
using UnityEngine.UI;

/// <summary>상점의 스킬 한 항목을 표시하는 재사용 가능한 UI 행입니다.</summary>
public sealed class SkillPurchaseRow : MonoBehaviour
{
    [SerializeField] private Image skillIcon;
    [SerializeField] private Text skillNameText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text priceText;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private GameObject soldIndicator;

    public Button PurchaseButton => purchaseButton;
    public GameObject SoldIndicator => soldIndicator;

    /// <summary>스킬마다 달라지는 표시 내용을 설정합니다.</summary>
    public void Configure(Sprite icon, string skillName, string description, int price)
    {
        if (skillIcon != null) skillIcon.sprite = icon;
        if (skillNameText != null) skillNameText.text = skillName;
        if (descriptionText != null) descriptionText.text = description;
        if (priceText != null) priceText.text = price.ToString("N0");
    }
}
