using System.Collections;
using UnityEngine;

public class DashAfterimage : MonoBehaviour
{
    [Header("잔상 설정")]
    [SerializeField] private float createDuration = 0.25f;
    [SerializeField] private float createInterval = 0.04f;
    [SerializeField] private float fadeDuration = 0.35f;
    [SerializeField] private PlayerCurrent playerCurrent;

    [Tooltip("색상 창의 A 값으로 알파(투명도)를 설정합니다.")]
    [SerializeField] private Color ghostColor =
        new Color(0.2f, 0.7f, 1f, 0.7f);

    [Header("쿨타임")]
    [SerializeField] private float cooldown = 1f;

    private bool isCreating;
    private float nextAvailableTime;

    private void Update()
    {
        if (!playerCurrent.IsSkillActive(Skill.Dash)) return;
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            TryCreateAfterimages();
        }
    }

    private void TryCreateAfterimages()
    {
        if (isCreating || Time.time < nextAvailableTime)
            return;

        nextAvailableTime = Time.time + cooldown;
        StartCoroutine(CreateAfterimages());
    }

    private IEnumerator CreateAfterimages()
    {
        isCreating = true;

        float elapsed = 0f;

        while (elapsed < createDuration)
        {
            CreateGhost();

            yield return new WaitForSeconds(createInterval);
            elapsed += createInterval;
        }

        isCreating = false;
    }

    private void CreateGhost()
    {
        SpriteRenderer[] renderers =
            GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer original in renderers)
        {
            if (original.sprite == null || !original.enabled)
                continue;

            GameObject ghostObject = new GameObject("Dash Ghost");

            ghostObject.transform.position =
                original.transform.position;

            ghostObject.transform.rotation =
                original.transform.rotation;

            ghostObject.transform.localScale =
                original.transform.lossyScale;

            SpriteRenderer ghost =
                ghostObject.AddComponent<SpriteRenderer>();

            ghost.sprite = original.sprite;
            ghost.flipX = original.flipX;
            ghost.flipY = original.flipY;

            // Inspector에서 설정한 색상 및 알파 적용
            ghost.color = ghostColor;

            ghost.sortingLayerID =
                original.sortingLayerID;

            ghost.sortingOrder =
                original.sortingOrder - 1;

            StartCoroutine(FadeGhost(ghost));
        }
    }

    private IEnumerator FadeGhost(SpriteRenderer ghost)
    {
        Color startColor = ghost.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            Color currentColor = startColor;
            currentColor.a = Mathf.Lerp(
                startColor.a,
                0f,
                elapsed / fadeDuration
            );

            ghost.color = currentColor;

            yield return null;
        }

        Destroy(ghost.gameObject);
    }
}