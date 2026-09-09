using System.Collections;
using UnityEngine;

public class Test : MonoBehaviour
{
    public PlayerCurrent playerCurrent;
    [SerializeField] private bool unlockAllOnStart;

    private void Start()
    {
        // 실수로 씬에 남아 있어도 명시적으로 켜지 않으면 증강을 해금하지 않습니다.
        if (!unlockAllOnStart || playerCurrent == null) return;
        StartCoroutine(Test123());
    }

    private IEnumerator Test123()
    {
        yield return new WaitForSeconds(5f);

        playerCurrent.SetSkillActive(Skill.Dash, true);
        playerCurrent.SetSkillActive(Skill.Amulet, true);
        playerCurrent.SetSkillActive(Skill.DokkebiFire, true);
        playerCurrent.SetSkillActive(Skill.DokkebiJump, true);
        playerCurrent.SetSkillActive(Skill.HeadButt, true);
    }
}
