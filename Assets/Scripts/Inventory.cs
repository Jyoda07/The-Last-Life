using UnityEngine;

public class Inventory : MonoBehaviour
{
    public ItemData currentItem;

    public bool IsEmpty()
    {
        return currentItem == null;
    }

    public void AddItem(ItemData item)
    {
        currentItem = item;
    }
    
    public void RemoveItem()
    {
        currentItem = null;
    }
}
