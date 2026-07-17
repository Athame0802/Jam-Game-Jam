using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public sealed class Interactable : MonoBehaviour
{
    [SerializeField] private Sprite interactionSprite;
    [SerializeField] private Vector3 spritePosition;
    [SerializeField] private UnityEvent onInteract;

    private SpriteRenderer promptRenderer;
    private bool playerInRange;

    private void Awake()
    {
        GameObject prompt = new GameObject("Interaction Prompt");
        prompt.transform.SetParent(transform, false);
        prompt.transform.localPosition = spritePosition;
        promptRenderer = prompt.AddComponent<SpriteRenderer>();
        promptRenderer.sprite = interactionSprite;
        promptRenderer.enabled = false;
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F)) onInteract?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        promptRenderer.enabled = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        promptRenderer.enabled = false;
    }
}
