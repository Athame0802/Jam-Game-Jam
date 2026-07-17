using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCurrent", menuName = "Game/Player Current")]
/// <summary>플레이어의 영혼 포인트와 구매한 스킬 상태를 씬과 별개로 보관하는 데이터 에셋입니다.</summary>
public sealed class PlayerCurrent : ScriptableObject
{
    [SerializeField, Min(0)] private int _soulPoints;
    private int soulPoints { get { return _soulPoints; } set { if (value < 0) _soulPoints = 0; if (value > 99999) _soulPoints = 99999; OnSoulPointChanged?.Invoke(); } }
    [SerializeField] private bool[] activeSkills = new bool[Enum.GetValues(typeof(Skill)).Length];
    public event Action OnSoulPointChanged;

    public int SoulPoints
    {
        get => soulPoints;
        set => soulPoints = Mathf.Max(0, value);
    }

    public event Action<Skill, bool> OnSkillActiveChanged;

    private void OnEnable() => EnsureArraySize();
    private void OnValidate() => EnsureArraySize();

    /// <summary>지정한 스킬이 활성화되어 있는지 확인합니다.</summary>
    public bool IsSkillActive(Skill skill)
    {
        EnsureArraySize();
        return activeSkills[(int)skill];
    }

    /// <summary>스킬 상태를 변경하고 변경 이벤트를 구독자에게 전달합니다.</summary>
    public void SetSkillActive(Skill skill, bool active)
    {
        EnsureArraySize();
        int index = (int)skill;
        if (activeSkills[index] == active) return;
        activeSkills[index] = active;
        OnSkillActiveChanged?.Invoke(skill, active);
    }

    private void EnsureArraySize()
    {
        int count = Enum.GetValues(typeof(Skill)).Length;
        if (activeSkills != null && activeSkills.Length == count) return;
        Array.Resize(ref activeSkills, count);
    }
}
