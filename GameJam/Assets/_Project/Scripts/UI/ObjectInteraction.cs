using UnityEngine;

public class ObjectInteraction : MonoBehaviour
{
    [Header("UI 설정")]
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private GameObject interactionGuide;

    [Header("게임 설정")]
    [SerializeField] private bool pauseWhileOpen = false;

    private bool playerIsNear;
    private bool isUIOpen;

    private void Start()
    {
        interactionUI.SetActive(false);

        if (interactionGuide != null)
            interactionGuide.SetActive(false);
    }

    private void Update()
    {
        // 플레이어가 가까울 때 F로 열거나 닫기
        if (playerIsNear && Input.GetKeyDown(KeyCode.F))
        {
            SetUIOpen(!isUIOpen);
        }

        // Esc로 닫기
        if (isUIOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            SetUIOpen(false);
        }
    }

    private void SetUIOpen(bool open)
    {
        isUIOpen = open;
        interactionUI.SetActive(open);

        if (interactionGuide != null)
            interactionGuide.SetActive(playerIsNear && !open);

        if (pauseWhileOpen)
            Time.timeScale = open ? 0f : 1f;

        // UI를 열면 마우스 표시
        Cursor.visible = open;
        Cursor.lockState = open
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = true;

        if (interactionGuide != null && !isUIOpen)
            interactionGuide.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = false;

        if (interactionGuide != null)
            interactionGuide.SetActive(false);

        if (isUIOpen)
            SetUIOpen(false);
    }

    private void OnDisable()
    {
        // 비활성화될 때 일시 정지가 남는 현상 방지
        if (pauseWhileOpen)
            Time.timeScale = 1f;
    }
}