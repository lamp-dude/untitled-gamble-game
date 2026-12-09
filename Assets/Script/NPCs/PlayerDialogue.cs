using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDialogue : MonoBehaviour
{
    public Camera playerCamera;
    public float interactDistance = 5f;
    public PlayerController playerController;
    public GameObject crosshair;
    public GameObject interactionPrompt;
    private NPCDialogue currentNPC;
    private bool isTalking;
    public bool IsTalking => isTalking;
    public bool HasTarget => currentNPC != null;

    void Awake()
    {
        interactionPrompt.SetActive(false);
    }

    void LateUpdate()
    {
        if (Keyboard.current == null) return;

        if (isTalking)
        {
            if (currentNPC == null || !currentNPC.isActiveAndEnabled || Keyboard.current.escapeKey.wasPressedThisFrame ||
                Vector3.Distance(transform.position, currentNPC.transform.position) > interactDistance + 1f)
            {
                EndDialogue();
                return;
            }
            if (currentNPC != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                currentNPC.NextLine();

            return;
        }

        currentNPC = null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            currentNPC = hit.collider.GetComponentInParent<NPCDialogue>();


        if (currentNPC != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            isTalking = true;

            interactionPrompt.SetActive(false);
            currentNPC.StartDialogue();
        }
    }

    public void EndDialogue()
    {
        if (currentNPC != null) currentNPC.Close();
        isTalking = false;
        currentNPC = null;
    }

    void OnDisable() => EndDialogue();
}
