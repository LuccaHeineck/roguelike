using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private const string InteractActionName = "Interact";

    private IInteractable closestInteractableInRange = null;

    private PlayerInput playerInput;
    private InputAction interactAction;

    private void Awake()
    {
        playerInput = GetComponentInParent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (playerInput == null)
        {
            Debug.LogWarning("InteractionDetector: no PlayerInput found in parents.");
            return;
        }

        interactAction = playerInput.actions.FindAction(InteractActionName);
        if (interactAction == null)
        {
            Debug.LogWarning($"InteractionDetector: action '{InteractActionName}' not found.");
            return;
        }

        interactAction.performed += OnInteractPerformed;
    }

    private void OnDisable()
    {
        if (interactAction != null)
            interactAction.performed -= OnInteractPerformed;

        interactAction = null;
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (!HasInteractableInRange())
            return;

        if (closestInteractableInRange.CanInteract())
            closestInteractableInRange.Interact();
    }

    // O objeto pode ter sido destruído na troca de sala; o == da Unity detecta isso, o ?. não
    private bool HasInteractableInRange()
    {
        if (closestInteractableInRange is Object interactableObject && interactableObject == null)
            closestInteractableInRange = null;

        return closestInteractableInRange != null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            closestInteractableInRange = interactable;
            closestInteractableInRange.ActivatePopUp();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == closestInteractableInRange)
        {
            closestInteractableInRange.DeactivatePopUp();
            closestInteractableInRange = null;
        }
    }
}
