using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShopManager : MonoBehaviour
{
    [SerializeField] private int[] skillPrices = new int[5];
    [SerializeField] private GameObject[] soldIndicators = new GameObject[5];
    [SerializeField] private Button[] purchaseButtons = new Button[5];
    [SerializeField] private GameObject shopCanvas;
    [SerializeField] private GameObject insufficientPointsCanvas;
    [SerializeField] private PlayerCurrent playerCurrent;
    [SerializeField, Min(0f)] private float warningDuration = 2f;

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

    private void Start() => RefreshUI();
    public void ToggleShop() => IsShopOpen = !IsShopOpen;

    public void RefreshUI()
    {
        if (shopCanvas != null) shopCanvas.SetActive(isShopOpen);
        if (!isShopOpen || playerCurrent == null) return;

        int count = System.Enum.GetValues(typeof(Skill)).Length;
        for (int i = 0; i < count; i++)
        {
            bool sold = playerCurrent.IsSkillActive((Skill)i);
            if (i < soldIndicators.Length && soldIndicators[i] != null) soldIndicators[i].SetActive(sold);
            if (i < purchaseButtons.Length && purchaseButtons[i] != null) purchaseButtons[i].interactable = !sold;
        }
    }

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
            StartCoroutine(ShowInsufficientPoints());
            return;
        }

        playerCurrent.SoulPoints -= skillPrices[index];
        playerCurrent.SetSkillActive(skill, true);
        RefreshUI();
    }

    public void PurchaseByIndex(int skillIndex)
    {
        if (System.Enum.IsDefined(typeof(Skill), skillIndex)) Purchase((Skill)skillIndex);
    }

    private IEnumerator ShowInsufficientPoints()
    {
        if (insufficientPointsCanvas == null) yield break;
        insufficientPointsCanvas.SetActive(true);
        yield return new WaitForSeconds(warningDuration);
        insufficientPointsCanvas.SetActive(false);
    }
}
