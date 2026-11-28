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
            currentHandItem.transform.localRotation = Quaternion.identity;
            currentHandItem.transform.localScale = Vector3.one;

        }
    }
}
