using JetBrains.Annotations;
using UnityEngine;

public class Pickable : Interactable
{
    public ItemData itemData;
    public Inventory inventory;

    private void Awake()
    {
        inventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
    }

    public override void Interact()
    {
        if(inventory.IsEmpty())
        {
            inventory.AddItem(itemData);
            Destroy(gameObject);
        }
    }
}
