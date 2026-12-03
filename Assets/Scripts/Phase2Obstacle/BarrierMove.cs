using UnityEngine;

public class BarrierMove : MonoBehaviour
{
    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 2f;
    public bool moveDown = false;

    private Vector3 targetPosition;

    private void Start()
    {
        targetPosition = transform.position - Vector3.up * distance;
    }

    private void Update()
    {
        if(moveDown)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }
}
