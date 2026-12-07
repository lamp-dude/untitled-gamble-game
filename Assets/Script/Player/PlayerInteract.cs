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

    void Start()
    {
        interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (isInteracting) return;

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

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                currentInteractable = hit.collider.gameObject;
            }
        }

        interactionPrompt.SetActive(currentInteractable != null);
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