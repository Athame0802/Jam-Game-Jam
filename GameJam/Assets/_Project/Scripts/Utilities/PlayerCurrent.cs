using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCurrent", menuName = "Game/Player Current")]
public sealed class PlayerCurrent : ScriptableObject
{
    [SerializeField, Min(0)] private int soulPoints;
    [SerializeField] private bool[] activeSkills = new bool[Enum.GetValues(typeof(Skill)).Length];

    public int SoulPoints
    {
        get => soulPoints;
        set => soulPoints = Mathf.Max(0, value);
    }

    public event Action<Skill, bool> OnSkillActiveChanged;

    private void OnEnable() => EnsureArraySize();
    private void OnValidate() => EnsureArraySize();

    public bool IsSkillActive(Skill skill)
    {
        EnsureArraySize();
        return activeSkills[(int)skill];
    }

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
