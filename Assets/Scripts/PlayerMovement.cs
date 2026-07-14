using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Vitesses")]
    public float walkSpeed = 2f;    // Alt : marche
    public float moveSpeed = 5f;    // Par défaut : SlowRun
    public float sprintSpeed = 8f;  // Shift : sprint

    [Header("Physique")]
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    [Header("Caméra")]
    public Transform cameraPivot;
    public float mouseSensitivity = 150f;
    public float turnSpeed = 10f; // vitesse à laquelle le perso s'oriente vers la direction de déplacement

    [Header("Animation")]
    public Animator animator;

    private CharacterController controller;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private bool sprinting;
    private bool walking;
    private bool jumpPressed;

    private float yaw;
    private float pitch;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpPressed = true;
        }
    }

    void Update()
    {
        // Lecture directe du clavier chaque frame (plus fiable que les callbacks d'Input Actions)
        if (Keyboard.current != null)
        {
            walking = Keyboard.current.cKey.isPressed;
            sprinting = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
        }

        // Souris & Rotation Caméra
        yaw += lookInput.x * mouseSensitivity * Time.deltaTime;
        pitch -= lookInput.y * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -30f, 45f);

        // Direction de déplacement basée sur l'orientation de la caméra (yaw uniquement)
        Quaternion camYawRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 camForward = camYawRotation * Vector3.forward;
        Vector3 camRight = camYawRotation * Vector3.right;

        Vector3 move = camForward * moveInput.y + camRight * moveInput.x;

        // Le perso tourne pour faire face à la direction de déplacement (seulement s'il bouge)
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * turnSpeed
            );
        }

        // La souris tourne uniquement la caméra (pas le perso)
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Priorité de vitesse : Marche > Sprint > Course lente
        float currentSpeed;
        if (walking)
            currentSpeed = walkSpeed;
        else if (sprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = moveSpeed;

        // Création du vecteur de déplacement final (Vitesse horizontale)
        Vector3 velocity = move * currentSpeed;

        // Gestion Gravité & Saut (Corrigée pour éviter de glisser et bloquer le saut)
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = -2f; // Petite force constante pour bien plaquer le perso au sol sur les pentes
            }

            if (jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpPressed = false; // Consomme l'input de saut immédiatement
            }
        }
        else
        {
            // Évite de stocker un saut si on l'a raté en l'air
            jumpPressed = false;
        }

        // Applique la gravité en l'air
        verticalVelocity += gravity * Time.deltaTime;

        // On fusionne la gravité avec le déplacement horizontal
        velocity.y = verticalVelocity;

        // UN SEUL appel à .Move() pour que la physique d'Unity reste parfaitement synchro
        controller.Move(velocity * Time.deltaTime);

        UpdateAnimator(move.magnitude, currentSpeed);
    }

    void UpdateAnimator(float inputMagnitude, float currentSpeed)
    {
        if (animator == null) return;

        // Speed = 0 si pas d'input, sinon la vitesse actuelle (walk/slowrun/sprint)
        float animSpeed = inputMagnitude > 0.01f ? currentSpeed : 0f;

        animator.SetFloat("Speed", animSpeed);
        animator.SetBool("IsGrounded", controller.isGrounded);
        animator.SetBool("IsJumping", !controller.isGrounded);
    }

    public void Die()
    {
        animator.SetTrigger("Death");
    }
}