using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>플레이어가 들어오면 Inspector에서 지정한 씬으로 이동하는 숏컷 출구입니다.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class ShortcutExit : MonoBehaviour
{
    [Header("이동할 맵")]
    [Tooltip("Build Settings에 등록된 씬 이름입니다. 이름이 입력되어 있으면 Build Index보다 우선합니다.")]
    [SerializeField] private string destinationSceneName;
    [Tooltip("Scene Name을 비워뒀을 때 사용할 Build Index입니다.")]
    [SerializeField, Min(0)] private int destinationBuildIndex;

    [Header("진입 설정")]
    [SerializeField] private LayerMask playerLayer = 1 << 8;
    [Tooltip("벽이 깨지는 순간 플레이어가 출구 판정과 겹쳐 즉시 이동하는 현상을 방지합니다.")]
    [SerializeField, Min(0f)] private float activationDelay = 0.25f;

    private float availableTime;
    private bool isLoading;

    private void OnEnable()
    {
        availableTime = Time.time + activationDelay;
        isLoading = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading || Time.time < availableTime)
            return;

        if ((playerLayer.value & (1 << other.gameObject.layer)) == 0)
            return;

        LoadDestination();
    }

    public void LoadDestination()
    {
        if (isLoading)
            return;

        if (!string.IsNullOrWhiteSpace(destinationSceneName))
        {
            if (!Application.CanStreamedLevelBeLoaded(destinationSceneName))
            {
                Debug.LogError($"숏컷 목적지 씬 '{destinationSceneName}'이 Build Settings에 없습니다.", this);
                return;
            }

            isLoading = true;
            SceneManager.LoadScene(destinationSceneName);
            return;
        }

        if (destinationBuildIndex < 0 || destinationBuildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"숏컷 목적지 Build Index {destinationBuildIndex}가 올바르지 않습니다.", this);
            return;
        }

        isLoading = true;
        SceneManager.LoadScene(destinationBuildIndex);
    }

    private void Reset()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        if (trigger != null)
            trigger.isTrigger = true;
    }

    private void OnValidate()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        if (trigger != null)
            trigger.isTrigger = true;
    }
}
