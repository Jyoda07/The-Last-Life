using UnityEngine;

public class LaserGunPick : Pickable
{
    public override void Interact()
    {
        if (inventory.IsEmpty())
        {
            inventory.AddItem(itemData);
            Destroy(gameObject);
        }
    }
}
