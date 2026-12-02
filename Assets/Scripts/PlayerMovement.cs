using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float currentSpeed;
    public Rigidbody rb;

    [Header("Animation")]
    public Animator animator;
    private StateMachine stateMachine;
    public IdleState IdleState { get; private set; }
    public WalkingState WalkingState { get; private set; }
    public SprintingState SprintingState { get; private set; }
    public JumpingState JumpingState { get; private set; }
    public LandingState LandingState { get; private set; }

    [Header("Sprinting")]

    [SerializeField] float walkSpeed = 5f;
    [SerializeField] float sprintSpeed = 9f;
    [SerializeField] float currentStamina;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float staminaDrainRate;
    [SerializeField] float staminaRestoreRate;

    private bool isSprinting;

    public bool IsSprinting => isSprinting;

    public bool IsMoving =>
        Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ||
        Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;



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
    public bool JumpRequested => jumpRequested;

    [Header("Respawn")]
    public Vector3 respawnPosition;
    public Quaternion respawnRotation;

    private Vector3 recoilVelocity;
    [SerializeField] private float recoilRecovery = 8f;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentSpeed = walkSpeed;
        currentStamina = maxStamina;

        //Anim setup
        stateMachine = new StateMachine();
        IdleState = new IdleState(this);
        WalkingState = new WalkingState(this);
        SprintingState = new SprintingState(this);
        JumpingState = new JumpingState(this);
        LandingState = new LandingState(this);

        stateMachine.ChangeState(IdleState);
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
        stateMachine.Update();
    }

    public void CheckGrounded()
    {
        IsGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public void ChangeState(IState newState)
    {
        stateMachine.ChangeState(newState);
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = respawnPosition;
        rb.rotation = respawnRotation;  
    }

    public void ApplyRecoil(Vector3 direction, float force)
    {
        direction.y = 0f;
        recoilVelocity += direction.normalized * force;
    }

    private void FixedUpdate()
    {
        CheckGrounded();

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

        Vector3 targetVelocity = moveDirection * currentSpeed + recoilVelocity;

        recoilVelocity = Vector3.MoveTowards(
            recoilVelocity,
            Vector3.zero,
            recoilRecovery * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(targetVelocity.x,rb.linearVelocity.y,targetVelocity.z);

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