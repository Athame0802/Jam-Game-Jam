using UnityEngine;

public class ObjectInteraction : MonoBehaviour
{
    [Header("UI 설정")]
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private GameObject interactionGuide;

    private bool playerIsNear;
    private bool isUIOpen;

    private void Start()
    {
        if (interactionUI == null)
        {
            Debug.LogError(
                "ObjectInteraction의 Interaction UI가 연결되지 않았습니다.",
                this
            );

            enabled = false;
            return;
        }

        interactionUI.SetActive(false);

        if (interactionGuide != null)
            interactionGuide.SetActive(false);
    }

    private void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.F))
        {
            SetUIOpen(!isUIOpen);
        }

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
    }

    // 2D에서는 함수 이름에도 반드시 2D가 붙어야 합니다.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = true;

        if (interactionGuide != null && !isUIOpen)
            interactionGuide.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = false;

        if (interactionGuide != null)
            interactionGuide.SetActive(false);

        if (isUIOpen)
            SetUIOpen(false);
    }
}