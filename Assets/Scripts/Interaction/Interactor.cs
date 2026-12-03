using UnityEngine;
using TMPro;

public class Interactor : MonoBehaviour
{
<<<<<<< HEAD
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private Inventory inventory;

    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private TextMeshProUGUI actionText;
=======
    [SerializeField] float interactDistance = 4.0f;
>>>>>>> 0b3ae2d937be5043810041158c7de8ec57d8c0af

    private void Update()
    {
        DetectInteraction();

        if (Input.GetKeyDown(KeyCode.E))
        {
<<<<<<< HEAD
            PerformInteraction();
        }
    }
=======
            Interactable interactable=hit.collider.GetComponentInParent<Interactable>();
>>>>>>> 0b3ae2d937be5043810041158c7de8ec57d8c0af

    private void DetectInteraction()
    {
        interactionPrompt.SetActive(false);

        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            Pickable pickable = hit.collider.GetComponentInParent<Pickable>();

            PuzzlePlaceholder placeholder =
                hit.collider.GetComponentInParent<PuzzlePlaceholder>();

            if (pickable != null && inventory.IsEmpty())
            {
                ShowPrompt("PICK UP " + pickable.itemData.itemName);
                return;
            }
            Phase1PuzzleBtn puzzleButton =
                hit.collider.GetComponentInParent<Phase1PuzzleBtn>();

            if (puzzleButton != null)
            {
                ShowPrompt("TO PRESS BUTTON");
                return;
            }

            if (placeholder != null && !inventory.IsEmpty())
            {
                bool validPlacement =
                    !placeholder.puzzleManager.puzzleSolved &&
                    inventory.currentItem == placeholder.requiredItem &&
                    placeholder.puzzleManager.IsCorrect(inventory.currentItem);

                if (validPlacement)
                {
                    ShowPrompt("PLACE " + inventory.currentItem.itemName);
                    return;
                }
            }
        }
    }

    private void ShowPrompt(string message)
    {
        actionText.text = message.ToUpper();
        interactionPrompt.SetActive(true);
    }

    private void PerformInteraction()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            Interactable interactable =
                hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}