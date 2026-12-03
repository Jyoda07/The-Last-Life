using UnityEngine;

public class SamuraiInteractable : Interactable
{
    [SerializeField] float rotationAmount = 90f;
    [SerializeField] int turns;
    [SerializeField] SamuraiManager samuraiManager;

    private int counter = 0;

    public override void Interact()
    {
        if(counter==turns)
        {
            return;
        }

        transform.Rotate(0, 0, rotationAmount);

        counter++;

        if(counter==turns)
        {
            samuraiManager.SamuraiSolved();
        }
    }
}
