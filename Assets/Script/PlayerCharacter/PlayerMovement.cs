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
    [Tooltip("Desactivar SOLO para la comparación del informe")]
    [SerializeField] private bool requireGround = true;

    private CharacterController controller;
    private PlayerInputReader input;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
    }

    void Update()
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);
        Jump();
        MoveCharacter(direction);
        UpdateAnimator();
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            1 - Mathf.Exp(-rotationSpeed * Time.deltaTime));
    }

    private void Jump()
    {
        // Se consume siempre: una pulsación en el aire se descarta, no se guarda
        if (!input.ConsumeJump()) return;
        if (requireGround && !controller.isGrounded) return;

        // v = raíz(2 * altura * |g|)
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        animator.SetTrigger("Jump");
    }

    private float Sprint()
    {
        return input.IsSprinting ? sprintSpeed : walkSpeed;
    }

    private void MoveCharacter(Vector3 direction)
    {
        // Pequeña fuerza hacia abajo para que isGrounded sea estable
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * Sprint();
        velocity.y = verticalVelocity;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        // Si golpea un techo, empieza a caer
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
    }

    private void UpdateAnimator()
    {
        bool isMoving = input.Move.sqrMagnitude >= 0.001f;

        animator.SetBool("isWalking", isMoving);
        animator.SetBool("isRunning", isMoving && input.IsSprinting);
        animator.SetBool("isGrounded", controller.isGrounded);
    }
}
