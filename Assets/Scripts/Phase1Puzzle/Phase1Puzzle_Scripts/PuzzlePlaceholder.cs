using UnityEngine;

public class PuzzlePlaceholder : Interactable
{
    public ItemData requiredItem;
    public PuzzleManager puzzleManager;
    public Inventory inventory;
    public Transform puzzlePosition;//add an empty object where the puzzle would be spawned


    public void Awake()
    {
        inventory=GameObject.FindWithTag("Player").GetComponent<Inventory>();   
    }

    public override void Interact()
    {
        if(inventory.IsEmpty())
        {
            return;
        }

        if(inventory.currentItem==requiredItem && puzzleManager.IsCorrect(inventory.currentItem))
        {
            GameObject placedMoon = Instantiate(inventory.currentItem.worldPrefab, puzzlePosition.position, Quaternion.Euler(0,0,180));

            puzzlePosition.position += Vector3.up * 0.2f;

            Rigidbody rb=placedMoon.GetComponent<Rigidbody>();

            if(rb!=null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
            
            inventory.RemoveItem();
            puzzleManager.Advance();
        }

    }
}
