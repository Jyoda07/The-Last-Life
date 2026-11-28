using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] float interactDistance = 3.0f;

    private void Update()
    {
        Ray ray= new Ray(transform.position, transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            Interactable interactable=hit.collider.GetComponent<Interactable>();

            if ((interactable != null) && (Input.GetKeyDown(KeyCode.E)))
            {
                interactable.Interact();
            }
        }
    }
}
