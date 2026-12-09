using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract: MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 5f;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject GearUI;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject crosshair;

    private GameObject currentInteractable;
    private bool isInteracting;
    private PlayerDialogue dialogue;
    private bool npcTarget;

    void Start()
    {
        dialogue = GetComponent<PlayerDialogue>();
        interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (isInteracting) return;
        if (dialogue != null && dialogue.IsTalking)
        {
            interactionPrompt.SetActive(false);
            return;
        }

        CheckForInteractable();

        if (currentInteractable != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Interact();
        }
    }

    void CheckForInteractable()
    {
        currentInteractable = null;
        npcTarget = false;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            // Dialogue owns the shared prompt while looking at an NPC.
            npcTarget = dialogue != null && hit.collider.GetComponentInParent<NPCDialogue>() != null;

            if (!npcTarget && hit.collider.CompareTag("Interactable"))
            {
                currentInteractable = hit.collider.gameObject;
            }
        }

        interactionPrompt.SetActive(currentInteractable != null || npcTarget);
    }

    void Interact()
    {
        isInteracting = true;

        interactionPrompt.SetActive(false);
        GearUI.SetActive(true);

        playerController.enabled = false;
        crosshair.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseInteraction()
    {
        isInteracting = false;

        GearUI.SetActive(false);
        playerController.enabled = true;
        crosshair.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
