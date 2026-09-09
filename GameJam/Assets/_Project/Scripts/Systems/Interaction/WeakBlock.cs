using UnityEngine;

/// <summary>Break 호출 시 비활성화되어 사라지는 약한 벽입니다.</summary>
public sealed class WeakBlock : MonoBehaviour, IBreakable
{
    public void Break()
    {
        SoundManager.TryPlay(Sound.WeakBlockBreak);
        gameObject.SetActive(false);
    }
}
