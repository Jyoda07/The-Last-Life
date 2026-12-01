using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float currentSpeed;
    public Rigidbody rb;
    public Animator animator;
    private StateMachine stateMachine;
    private IdleState idleState;

    [Header("Sprinting")]

    [SerializeField] float walkSpeed = 5f;
    [SerializeField] float sprintSpeed = 9f;
    [SerializeField] float currentStamina;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float staminaDrainRate;
    [SerializeField] float staminaRestoreRate;

    private bool isSprinting;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;

    public float NormalizedStamina =>
        maxStamina > 0 ? currentStamina / maxStamina : 0f;

    [Header("Jumping")]
    public float jumpForce;

    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius;
    [SerializeField] LayerMask groundLayer;

    public bool IsGrounded { get; private set; }

    private bool jumpRequested;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentSpeed = walkSpeed;
        currentStamina = maxStamina;

        //Anim setup
        //stateMachine = new StateMachine();
        //idleState = new IdleState(this);
        //stateMachine.ChangeState(idleState);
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
        
        if(Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        //Anim Update
        //stateMachine.Update();
    }

    public void CheckGrounded()
    {
        IsGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void FixedUpdate()
    {
        CheckGrounded();

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        Vector3 targetVelocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        if (jumpRequested)
        {
            if (IsGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }

            jumpRequested = false;
        }
    }
}
