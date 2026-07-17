using UnityEngine;
using System.Collections;

public class CameraZoomEffect : MonoBehaviour
{
    [SerializeField] Camera targetCamera;
    [SerializeField] float zoomSize = 3f;
    [SerializeField] float duration = 0.25f;

    float originalSize;
    Coroutine zoomRoutine;

    void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        originalSize = targetCamera.orthographicSize;
    }

    public void PlayZoom()
    {
        if (zoomRoutine != null)
            StopCoroutine(zoomRoutine);

        zoomRoutine = StartCoroutine(ZoomRoutine());
    }

    IEnumerator ZoomRoutine()
    {
        float startSize = targetCamera.orthographicSize;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // 끝부분에서 부드럽게 감속
            t = 1f - Mathf.Pow(1f - t, 3f);

            targetCamera.orthographicSize =
                Mathf.Lerp(startSize, zoomSize, t);

            yield return null;
        }

        targetCamera.orthographicSize = zoomSize;
        zoomRoutine = null;
    }

    public void ResetZoom()
    {
        targetCamera.orthographicSize = originalSize;
    }
}