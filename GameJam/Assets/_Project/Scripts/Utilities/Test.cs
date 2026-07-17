using System.Collections;
using UnityEngine;

public class Test : MonoBehaviour
{
    public PlayerCurrent playerCurrent;

    private void Start()
    {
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