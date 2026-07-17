using UnityEngine;

public class OpenInterfaceInteraction : MonoBehaviour
{
    [Header("열고 닫을 UI")]
    [SerializeField] private GameObject interfacePanel;
    [SerializeField] private GameObject darkBackground;

    [Header("설정")]
    [SerializeField] private KeyCode interactionKey = KeyCode.F;
    [SerializeField] private bool pauseGameWhenOpen = false;

    private bool playerIsNear;
    private bool interfaceIsOpen;

    private void Start()
    {
        SetInterface(false);
    }

    private void Update()
    {
        if (!playerIsNear)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            SetInterface(!interfaceIsOpen);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerIsNear = false;

        // 플레이어가 멀어지면 자동으로 닫기
        SetInterface(false);
    }

    public void CloseInterface()
    {
        SetInterface(false);
    }

    private void SetInterface(bool open)
    {
        interfaceIsOpen = open;

        if (darkBackground != null)
            darkBackground.SetActive(open);

        if (interfacePanel != null)
            interfacePanel.SetActive(open);

        if (pauseGameWhenOpen)
            Time.timeScale = open ? 0f : 1f;
    }

    private void OnDisable()
    {
        if (pauseGameWhenOpen && interfaceIsOpen)
            Time.timeScale = 1f;
    }
}
