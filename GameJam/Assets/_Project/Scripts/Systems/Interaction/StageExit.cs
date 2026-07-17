using UnityEngine;

/// <summary>씬 오브젝트 참조 대신 현재 GameManager 싱글톤을 통해 다음 스테이지로 이동합니다.</summary>
public sealed class StageExit : MonoBehaviour
{
    public void LoadNextStage()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null)
            manager = FindObjectOfType<GameManager>();

        if (manager == null)
        {
            Debug.LogWarning("다음 스테이지로 이동할 GameManager를 찾지 못했습니다.");
            return;
        }

        manager.LoadNextStage();
    }
}
