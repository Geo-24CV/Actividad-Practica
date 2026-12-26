using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [Header("Movimiento")]
    [FormerlySerializedAs("speed")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Salto")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Multi-Idle")]
    [SerializeField] private int idleCount = 3;
    [SerializeField] private float idleChangeTime = 4f;

    private CharacterController controller;
    private PlayerInputReader input;

    public StateMachine machine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerWalkingState walkingState { get; private set; }
    public PlayerRunningState runningState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerFallingState fallingState { get; private set; }

    public Animator Animator => animator;
    public float VerticalVelocity { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public bool IsMoving => input.Move.sqrMagnitude >= 0.001f;
    public bool IsSprinting => input.IsSprinting;
    public float WalkSpeed => walkSpeed;
    public float SprintSpeed => sprintSpeed;
    public int IdleCount => idleCount;
    public float IdleChangeTime => idleChangeTime;
    // Evita que un parpadeo de isGrounded active la caída
    public bool StartedFalling => !IsGrounded && VerticalVelocity < -3f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();

        machine = new StateMachine();
        idleState = new PlayerIdleState(this);
        walkingState = new PlayerWalkingState(this);
        runningState = new PlayerRunningState(this);
        jumpState = new PlayerJumpState(this);
        fallingState = new PlayerFallingState(this);
    }

    void Start()
    {
        machine.ChangeState(idleState);
    }

    void Update()
    {
        // Se consume siempre: una pulsación en el aire se descarta
        JumpPressed = input.ConsumeJump();
        machine.Tick();
    }

    public void Move(float speed)
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        direction = Vector3.ClampMagnitude(direction, 1f);

        if (direction.sqrMagnitude >= 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                target,
                1 - Mathf.Exp(-rotationSpeed * Time.deltaTime));
        }

        if (IsGrounded && VerticalVelocity < 0f)
            VerticalVelocity = -2f;

        VerticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * speed;
        velocity.y = VerticalVelocity;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        if ((flags & CollisionFlags.Above) != 0 && VerticalVelocity > 0f)
            VerticalVelocity = 0f;
    }

    public void ApplyJumpVelocity()
    {
        VerticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    // Decide a qué estado de suelo volver
    public IState GroundState()
    {
        if (!IsMoving) return idleState;
        return IsSprinting ? runningState : walkingState;
    }
}
