using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>외궁 귀환, 게임 시작, 다음 스테이지 이동을 담당하는 씬 관리 싱글톤입니다.</summary>
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField, Min(0)] private int outerPalaceSceneIndex = 2;
    [SerializeField, Min(0)] private int pondGardenSceneIndex = 4;
    private bool isLoadingScene;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        Instance = null;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoadingScene = false;
    }

    /// <summary>플레이어를 외궁 씬으로 이동시킵니다.</summary>
    public void GoToLobby() => LoadScene(outerPalaceSceneIndex);
    /// <summary>게임의 첫 스테이지인 연못 정원으로 이동시킵니다.</summary>
    public void StartGame() => LoadScene(pondGardenSceneIndex);

    /// <summary>현재 Build Index 바로 다음에 배치된 씬을 불러옵니다.</summary>
    public void LoadNextStage()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        // Scene.buildIndex가 에디터의 이전 상태를 가리키는 경우가 있어
        // 현재 씬의 실제 경로를 기준으로 Build Settings 인덱스를 다시 찾습니다.
        int currentIndex = SceneUtility.GetBuildIndexByScenePath(activeScene.path);

        if (currentIndex < 0 && activeScene.buildIndex >= 0 && activeScene.buildIndex < sceneCount)
            currentIndex = activeScene.buildIndex;

        if (currentIndex < 0)
        {
            Debug.LogWarning($"현재 씬 '{activeScene.name}'이 Build Settings에 없습니다.");
            return;
        }

        int nextIndex = currentIndex + 1;
        if (nextIndex >= sceneCount)
        {
            Debug.LogWarning(
                $"다음 스테이지가 Build Settings에 없습니다. " +
                $"현재 씬: {activeScene.name} ({currentIndex}), 등록된 씬 수: {sceneCount}");
            return;
        }

        string nextScenePath = SceneUtility.GetScenePathByBuildIndex(nextIndex);
        Debug.Log($"스테이지 이동: {activeScene.name} ({currentIndex}) -> {nextScenePath} ({nextIndex})");
        LoadScene(nextIndex);
    }

    private void LoadScene(int buildIndex)
    {
        if (isLoadingScene) return;

        int sceneCount = SceneManager.sceneCountInBuildSettings;
        if (buildIndex < 0 || buildIndex >= sceneCount)
        {
            Debug.LogError($"씬 Build Index {buildIndex}가 유효하지 않습니다. 등록된 씬 수: {sceneCount}", this);
            return;
        }

        isLoadingScene = true;
        SceneManager.LoadScene(buildIndex);
    }
}
