using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>외궁 귀환, 게임 시작, 다음 스테이지 이동을 담당하는 씬 관리 싱글톤입니다.</summary>
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField, Min(0)] private int outerPalaceSceneIndex = 1;
    [SerializeField, Min(0)] private int pondGardenSceneIndex = 2;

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
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            Debug.LogWarning("다음 스테이지가 Build Settings에 없습니다.");
    }
}
