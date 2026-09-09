using UnityEngine;

/// <summary>Sound enum 순서대로 AudioClip을 보관하는 효과음 목록입니다.</summary>
[CreateAssetMenu(fileName = "DefaultSoundLibrary", menuName = "Game/Audio/Sound Library")]
public sealed class SoundLibrary : ScriptableObject
{
    [SerializeField] private AudioClip[] clips = new AudioClip[(int)Sound.Count];

    public AudioClip GetClip(Sound sound)
    {
        int index = (int)sound;
        if (index < 0 || index >= clips.Length)
            return null;

        return clips[index];
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        int requiredCount = (int)Sound.Count;
        if (clips == null || clips.Length != requiredCount)
            System.Array.Resize(ref clips, requiredCount);
    }
#endif
}
