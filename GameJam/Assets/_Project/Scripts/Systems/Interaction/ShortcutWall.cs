using UnityEngine;
using UnityEngine.Events;

/// <summary>장승 박치기로만 파괴되며 숨겨진 숏컷 출구를 여는 벽입니다.</summary>
public sealed class ShortcutWall : MonoBehaviour, IBreakable
{
    [Header("파괴할 벽 구성요소")]
    [SerializeField] private SpriteRenderer[] wallRenderers;
    [SerializeField] private Collider2D[] wallColliders;

    [Header("파괴 후 활성화")]
    [Tooltip("벽이 깨졌을 때 생성할 맵 이동 프리팹입니다.")]
    [SerializeField] private GameObject destinationPrefab;
    [Tooltip("비워두면 벽 오브젝트 위치에 생성합니다.")]
    [SerializeField] private Transform spawnPoint;
    [Tooltip("생성된 DestinationPoint가 이동시킬 씬 이름입니다.")]
    [SerializeField] private string destinationSceneName;
    [Tooltip("프리팹이 지정되지 않았을 때만 사용하는 기존 출구 오브젝트입니다.")]
    [SerializeField] private GameObject shortcutExit;
    [SerializeField] private UnityEvent onBroken;

    private bool isBroken;

    private void Awake()
    {
        if (destinationPrefab == null && shortcutExit != null)
            shortcutExit.SetActive(false);
    }

    /// <summary>HeadbuttSkill의 박치기 판정에서 호출됩니다.</summary>
    public void Break()
    {
        if (isBroken)
            return;

        isBroken = true;
        SoundManager.TryPlay(Sound.WeakBlockBreak);

        foreach (SpriteRenderer wallRenderer in wallRenderers)
        {
            if (wallRenderer != null)
                wallRenderer.enabled = false;
        }

        foreach (Collider2D wallCollider in wallColliders)
        {
            if (wallCollider != null)
                wallCollider.enabled = false;
        }

        SpawnDestination();

        onBroken?.Invoke();
    }

    private void SpawnDestination()
    {
        if (destinationPrefab != null)
        {
            Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
            Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            GameObject destination = Instantiate(destinationPrefab, position, rotation);

            StageExit stageExit = destination.GetComponentInChildren<StageExit>(true);
            if (stageExit != null)
                stageExit.SetDestinationScene(destinationSceneName);
            else
                Debug.LogWarning("생성한 맵 이동 프리팹에 StageExit이 없습니다.", destination);

            return;
        }

        if (shortcutExit != null)
            shortcutExit.SetActive(true);
    }
}
