using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>외궁 귀환, 게임 시작, 다음 스테이지 이동을 담당하는 씬 관리 싱글톤입니다.</summary>
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField, Min(0)] private int outerPalaceSceneIndex = 2;
    [SerializeField, Min(0)] private int pondGardenSceneIndex = 4;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>플레이어를 외궁 씬으로 이동시킵니다.</summary>
    public void GoToLobby() => SceneManager.LoadScene(outerPalaceSceneIndex);
    /// <summary>게임의 첫 스테이지인 연못 정원으로 이동시킵니다.</summary>
    public void StartGame() => SceneManager.LoadScene(pondGardenSceneIndex);

    /// <summary>현재 Build Index 바로 다음에 배치된 씬을 불러옵니다.</summary>
    public void LoadNextStage()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        int currentIndex = activeScene.buildIndex;

        // 편집기에서 씬을 직접 열었을 때 buildIndex가 -1로 반환되는 경우를 보완합니다.
        if (currentIndex < 0 || currentIndex >= SceneManager.sceneCountInBuildSettings)
        {
            currentIndex = -1;
            for (int index = 0; index < SceneManager.sceneCountInBuildSettings; index++)
            {
                if (SceneUtility.GetScenePathByBuildIndex(index) != activeScene.path)
                    continue;

                currentIndex = index;
                break;
            }
        }

        if (currentIndex < 0)
        {
            Debug.LogWarning($"현재 씬 '{activeScene.name}'이 Build Settings에 없습니다.");
            return;
        }

        int nextIndex = currentIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            Debug.LogWarning("다음 스테이지가 Build Settings에 없습니다.");
    }
}
