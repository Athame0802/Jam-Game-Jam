using UnityEngine;

/// <summary>씬 오브젝트 참조 대신 현재 GameManager 싱글톤을 통해 다음 스테이지로 이동합니다.</summary>
public sealed class StageExit : MonoBehaviour
{
    [Tooltip("비워두면 다음 스테이지로 이동하고, 입력하면 해당 씬으로 이동합니다.")]
    [SerializeField] private string destinationSceneName;

    public void SetDestinationScene(string sceneName)
    {
        destinationSceneName = sceneName;
    }

    public void LoadNextStage()
    {
        if (!string.IsNullOrWhiteSpace(destinationSceneName))
        {
            if (!Application.CanStreamedLevelBeLoaded(destinationSceneName))
            {
                Debug.LogError($"목적지 씬 '{destinationSceneName}'이 Build Settings에 없습니다.", this);
                return;
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene(destinationSceneName);
            return;
        }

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
