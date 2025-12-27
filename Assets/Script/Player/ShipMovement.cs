using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(ShipAnimation))]
public class ShipMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float limitX = 2.5f;

    [Header("Shoot")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    private Rigidbody2D rb;
    private ShipAnimation shipAnimation;

    private Vector2 moveInput;
    private InputSystem_Actions input;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        shipAnimation = GetComponent<ShipAnimation>();

        input = new InputSystem_Actions();
        input.Player.Move.performed += OnMove;
        input.Player.Move.canceled += OnMove;
    }

    void OnEnable()
    {
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }

    void FixedUpdate()
    {
        Vector3 localPos = transform.localPosition;
        localPos.x = Mathf.Clamp(localPos.x, -limitX, limitX);
        transform.localPosition = localPos;

        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        
        shipAnimation.UpdateMove(moveInput.x);
    }
    
    public void ShootButton()
    {
        Shoot();
        AudioManager.Instance.ShotSound();
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }
}