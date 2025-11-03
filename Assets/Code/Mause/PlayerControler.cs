using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    public CharacterController characterController;
    public Animator animator;
    public float speed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    public CapsuleCollider capsuleCollider; // Collider referansý
    public float crouchHeight = 0.1f;
    public float crouchRadius = 0.1f;
    public float crouchSpeed = 10f;

    private float originalSpeed;
    private float originalHeight;
    private float originalRadius;

    private Vector3 velocity;
    private bool isGrounded;
    private bool isJumping;
    public UnityEvent onCtrlPressed;
    void Start()
    {
        characterController = GetComponent<CharacterController>();

        originalSpeed = speed;
        if (capsuleCollider != null)
        {
            originalHeight = capsuleCollider.height;
            originalRadius = capsuleCollider.radius;
        }
    }

    void Update()
    {
        isGrounded = characterController.isGrounded;
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            onCtrlPressed?.Invoke();
        }

        // --- CTRL basýlý mý ---
        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

        if (animator != null)
            animator.SetBool("Crouch", isCrouching);

        if (capsuleCollider != null)
        {
            if (isCrouching)
            {
                capsuleCollider.height = crouchHeight;
                capsuleCollider.radius = crouchRadius;
                capsuleCollider.center = Vector3.zero;
                speed = crouchSpeed;
            }
            else
            {
                capsuleCollider.height = originalHeight;
                capsuleCollider.radius = originalRadius;
                speed = originalSpeed;
            }
        }

        // --- Yere basýyorsa düþüþü sýfýrla ---
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
            if (isJumping)
            {
                animator.SetTrigger("JumpDown");
                isJumping = false;
            }
        }

        // --- Hareket ---
        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.W)) z += 1f;
        if (Input.GetKey(KeyCode.S)) z -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.A)) x -= 1f;

        Vector3 move = transform.right * x + transform.forward * z;
        characterController.Move(move * speed * Time.deltaTime);

        // --- Animasyon yürüme ---
        bool isWalking = move.magnitude > 0f && isGrounded && !isJumping;
        animator.SetBool("Walk", isWalking);

        // --- Jump ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            animator.SetTrigger("JumpStart");
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            isJumping = true;
        }

        if (!isGrounded && velocity.y > 0 && isJumping)
            animator.SetTrigger("JumpLoop");

        // --- Yerçekimi ---
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
}
