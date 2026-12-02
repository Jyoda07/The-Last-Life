using UnityEngine;

public class HandController : MonoBehaviour
{
    public Inventory inventory;
    public GameObject currentHandItem;

    private void Update()
    {
        if (inventory.currentItem != null && currentHandItem == null)
        {
            currentHandItem = Instantiate(
                inventory.currentItem.handPrefab,
                transform
            );
            currentHandItem.transform.localPosition = Vector3.zero;
            currentHandItem.transform.localRotation =inventory.currentItem.handPrefab.transform.rotation;

        }

        if(inventory.currentItem==null && currentHandItem!=null)
        {
            Destroy(currentHandItem);
            currentHandItem = null;
        }

        if(Input.GetKeyDown(KeyCode.G))
        {
            DropItem();
        }
    }

    private void DropItem()
    {
        if(inventory.IsEmpty())
        {
            return;
        }

        ItemData item = inventory.currentItem;

        Vector3 dropPosition=transform.position+transform.forward*0.8f;

        Instantiate(item.worldPrefab, dropPosition, Quaternion.Euler(0,0,180));

        inventory.RemoveItem();
    }
}
