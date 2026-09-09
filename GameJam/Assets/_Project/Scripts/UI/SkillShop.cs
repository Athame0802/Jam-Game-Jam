using UnityEngine;

public class SkillShop : MonoBehaviour
{
    [SerializeField] private PurchasedSkillUI purchasedSkillUI;

    public void BuySkill(SkillData skill)
    {
        // 돈 확인 및 차감
        // 스킬 해금 처리

        purchasedSkillUI.AddPurchasedSkill(skill);
    }
}