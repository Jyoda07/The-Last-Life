using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] float mouseSensitivity = 200.0f;
    private float xRotation = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        xRotation -= mouseY;
        xRotation=Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation=Quaternion.Euler(xRotation,0f,0f);

        transform.parent.Rotate(Vector3.up * mouseX);
    }
}
