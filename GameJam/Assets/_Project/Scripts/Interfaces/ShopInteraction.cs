using UnityEngine;

public class ShopInteraction : MonoBehaviour
{
    [Header("상점 UI 설정")]
    [SerializeField] private Canvas shopCanvas;

    private bool playerInRange;
    private bool shopIsOpen;

    private void Awake()
    {
        if (shopCanvas != null)
            shopCanvas.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            shopIsOpen = !shopIsOpen;
            shopCanvas.gameObject.SetActive(shopIsOpen);
        }

        if (shopIsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseShop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            CloseShop();
        }
    }

    private void CloseShop()
    {
        shopIsOpen = false;

        if (shopCanvas != null)
            shopCanvas.gameObject.SetActive(false);
    }
}