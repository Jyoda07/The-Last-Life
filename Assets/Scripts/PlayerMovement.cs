using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float currentSpeed;
    public Rigidbody rb;

    [Header("Sprinting")]

    [SerializeField] float walkSpeed = 5f;
    [SerializeField] float sprintSpeed = 9f;
    [SerializeField] float currentStamina;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float staminaDrainRate = 20f;
    [SerializeField] float staminaRestoreRate = 15f;

    private bool isSprinting;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;

    public float NormalizedStamina =>
        maxStamina > 0 ? currentStamina / maxStamina : 0f;

    [Header("Jumping")]
    [SerializeField] float jumpForce;
    [SerializeField] float jumpTimer;
    [SerializeField] float jumpCooldown;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentSpeed = walkSpeed;
        currentStamina = maxStamina;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift) && currentStamina > 0 &&
        (Mathf.Abs(Input.GetAxis("Horizontal")) > 0.01f ||
     Mathf.Abs(Input.GetAxis("Vertical")) > 0.01f))
        {
            isSprinting = true;
            currentSpeed = sprintSpeed;
            currentStamina -= staminaDrainRate * Time.deltaTime;
        }
        else
        {
            isSprinting = false;
            currentSpeed = walkSpeed;
        }

        if (currentStamina <= 0)
        {
            currentStamina = 0;
            isSprinting = false;
        }

        if (!isSprinting)
        {
            currentSpeed = walkSpeed;
            currentStamina += staminaRestoreRate * Time.deltaTime;           
        }

        if(currentStamina>maxStamina)
        {
            currentStamina = maxStamina;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

        jumpTimer-=Time.deltaTime;
        
        if(jumpTimer<=0f)
        {
            jumpTimer = 0f;
        }
    }

    private void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        Vector3 targetVelocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        if(Input.GetKey(KeyCode.Space) && jumpTimer<=0)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpTimer+= jumpCooldown;
        }
    }
}
