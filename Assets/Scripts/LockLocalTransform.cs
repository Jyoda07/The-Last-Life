using UnityEngine;

public class LockLocalTransform : MonoBehaviour
{
    public Vector3 startLocation;
    public Quaternion startRotation;
    public Vector3 startScale;

    private void Awake()
    {
        startLocation = transform.localPosition;
        startRotation = transform.localRotation;
        startScale = transform.localScale;
    }

    private void LateUpdate()
    {
        transform.localPosition = startLocation;
        transform.localRotation = startRotation;
        transform.localScale = startScale;
    }
}
