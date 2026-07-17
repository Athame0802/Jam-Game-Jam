using UnityEngine;

/// <summary>BGMTrack enum 순서대로 BGM AudioClip을 보관합니다.</summary>
[CreateAssetMenu(fileName = "DefaultBGMLibrary", menuName = "Game/Audio/BGM Library")]
public sealed class BGMLibrary : ScriptableObject
{
    [SerializeField] private AudioClip[] clips = new AudioClip[(int)BGMTrack.Count];

    public AudioClip GetClip(BGMTrack track)
    {
        int index = (int)track;
        if (index < 0 || index >= clips.Length)
            return null;

        return clips[index];
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        int requiredCount = (int)BGMTrack.Count;
        if (clips == null || clips.Length != requiredCount)
            System.Array.Resize(ref clips, requiredCount);
    }
#endif
}
