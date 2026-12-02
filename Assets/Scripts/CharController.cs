using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharController : MonoBehaviour
{
    [Header("Respawn")]
    public GameObject playerPrefab;
    public Transform checkPoint;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -10f;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    [Header("References")]
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;

    // platform referansı (iki sistem için ortak)
    private object currentPlatform;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    // platform düzenleme

    public void SetPlatform(SmoothMoveTrigger platform)
    {
        currentPlatform = platform;
    }

    public void SetPlatform(MovingPlatform platform)
    {
        currentPlatform = platform;
    }

    public void ClearPlatform(SmoothMoveTrigger platform)
    {
        if (currentPlatform == (object)platform)
            currentPlatform = null;
    }

    public void ClearPlatform(MovingPlatform platform)
    {
        if (currentPlatform == (object)platform)
            currentPlatform = null;
    }

    // oyuncu hareketi
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(horizontal, 0f, vertical).normalized;

        bool isMoving = move.magnitude > 0.1f;
        bool isGrounded = controller.isGrounded;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isGround", isGrounded);

        Vector3 finalMove = Vector3.zero;

        // oyuncu hareketi
        if (isMoving)
        {
            finalMove += move * moveSpeed;

            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // yerçekimi
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        finalMove += velocity;

        // platfom hareketi
        if (currentPlatform != null)
        {
            if (currentPlatform is SmoothMoveTrigger smooth)
            {
                finalMove += smooth.DeltaMovement / Time.deltaTime;
            }
            else if (currentPlatform is MovingPlatform moving)
            {
                finalMove += moving.DeltaMovement / Time.deltaTime;
            }
        }

        controller.Move(finalMove * Time.deltaTime);
    }
}