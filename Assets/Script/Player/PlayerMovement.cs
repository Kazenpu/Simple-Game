using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerEvent))]
[RequireComponent(typeof(PlayerAnimation))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerEvent playerEvent;
    private PlayerAnimation playerAnimation;
    private PlayerAttribute attribute;

    private Vector2 moveInput;
    private InputSystem_Actions input;

    private int currentJumpCount = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerEvent = GetComponent<PlayerEvent>();
        playerAnimation = GetComponent<PlayerAnimation>();
        attribute = GetComponent<PlayerAttribute>();

        input = new InputSystem_Actions();
        input.Player.Move.performed += OnMove;
        input.Player.Move.canceled += OnMove;
        input.Player.Jump.performed += OnJump;
    }

    public void JumpButton()
    {
        if (currentJumpCount >= attribute.maxJumpCount) return;
        Jump();
    }

    void OnEnable()
    {
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        if (playerEvent.IsGrounded)
        {
            currentJumpCount = 0;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * attribute.CurrentSpeed, rb.linearVelocity.y);
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        playerAnimation.UpdateMove(moveInput.x);
    }

    void OnJump(InputAction.CallbackContext ctx)
    {
        if (currentJumpCount >= attribute.maxJumpCount) return;

        Jump();
    }

    void Jump()
    {
        currentJumpCount++;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, attribute.jumpForce);

        playerAnimation.UpdateJump();
    }
}