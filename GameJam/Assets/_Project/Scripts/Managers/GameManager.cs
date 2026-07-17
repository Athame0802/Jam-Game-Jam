using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField, Min(0)] private int outerPalaceSceneIndex;
    [SerializeField, Min(0)] private int pondGardenSceneIndex = 1;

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

    public void GoToLobby() => SceneManager.LoadScene(outerPalaceSceneIndex);
    public void StartGame() => SceneManager.LoadScene(pondGardenSceneIndex);

    public void LoadNextStage()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            Debug.LogWarning("다음 스테이지가 Build Settings에 없습니다.");
    }
}
