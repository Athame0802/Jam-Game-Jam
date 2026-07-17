using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("추적 대상")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.2f;

    [Header("카메라 이동 범위")]
    [SerializeField] private SpriteRenderer background;

    private Camera cam;
    private Vector3 velocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null || background == null) return;

        // 캐릭터를 따라갈 카메라 위치
        Vector3 desiredPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        // 카메라 화면 크기
        float cameraHalfHeight = cam.orthographicSize;
        float cameraHalfWidth = cameraHalfHeight * cam.aspect;

        // 배경 이미지의 월드 좌표 경계
        Bounds bounds = background.bounds;

        float minX = bounds.min.x + cameraHalfWidth;
        float maxX = bounds.max.x - cameraHalfWidth;
        float minY = bounds.min.y + cameraHalfHeight;
        float maxY = bounds.max.y - cameraHalfHeight;

        // 배경이 카메라보다 작은 경우 중앙에 고정
        float clampedX = minX > maxX
            ? bounds.center.x
            : Mathf.Clamp(desiredPosition.x, minX, maxX);

        float clampedY = minY > maxY
            ? bounds.center.y
            : Mathf.Clamp(desiredPosition.y, minY, maxY);

        Vector3 limitedPosition = new Vector3(
            clampedX,
            clampedY,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            limitedPosition,
            ref velocity,
            smoothTime
        );
    }
}