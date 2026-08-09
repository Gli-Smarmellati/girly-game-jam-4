using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime
{
    public class PlayerMovementScript : MonoBehaviour
    {
        [SerializeField] private float speed = 3.5f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private InputActionAsset inputActions;

        [Space]
        [SerializeField] private float coyoteTime = 0.2f;
        [SerializeField] private float inputBuffer = 0.2f;
        [SerializeField] private float jumpCanceler = 0.5f;

        [Space]
        [SerializeField] private float groundAngleThreshold = 45f;
        [SerializeField] private float groundCheckDistance = 0.1f;
        [SerializeField] private ContactFilter2D groundCastFilter;

        private Vector2 velocity;

        private InputAction moveAction;
        private InputAction jumpAction;

        private Rigidbody2D rb;
        private Collider2D col;
        private SpriteRenderer sprite;

        private bool onGround = true;

        private float coyoteTimer;
        private float inputTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            sprite = GetComponentInChildren<SpriteRenderer>();

            moveAction = inputActions.FindAction("Player/Move");
            jumpAction = inputActions.FindAction("Player/Jump");

            moveAction.performed += OnMove;
            moveAction.canceled += OnMove;

            jumpAction.performed += OnJump;
            jumpAction.canceled += OnJumpCanceld;
        }

        private void OnJumpCanceld(InputAction.CallbackContext context)
        {
           if(rb.linearVelocity.y > 0)
           {
               rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCanceler);
           }
        }

        private void OnEnable()
        {
            moveAction.Enable();
            jumpAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            jumpAction.Disable();
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            velocity = context.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            inputTimer = inputBuffer;
        }

        private void FixedUpdate()
        {
            onGround = RaycastGround();

            rb.linearVelocity = new Vector2(
                velocity.x * speed,
                rb.linearVelocity.y
            );

            if (velocity.x > 0)
            {
                sprite.flipX = false;
            }
            else if (velocity.x < 0)
            {
                sprite.flipX = true;
            }

            if (onGround)
            {
                coyoteTimer = coyoteTime;
            }
            else
            {
                coyoteTimer -= Time.fixedDeltaTime;
            }

            inputTimer -= Time.fixedDeltaTime;

            OnJumpBuffer();
        }

        private bool RaycastGround()
        {
            var bounds = col.bounds;
            var hitCount = Physics2D.BoxCast(
                bounds.center,
                bounds.size,
                0f,
                Vector2.down,
                groundCastFilter,
                results,
                groundCheckDistance
            );

            for (var i = 0; i < hitCount; i++)
            {
                var hit = results[i];
                if (hit.collider == col) continue;

                var angle = Vector2.Angle(hit.normal, Vector2.up);
                if (angle <= groundAngleThreshold)
                {
                    return true;
                }
            }

            return false;
        }

        private RaycastHit2D[] results = new RaycastHit2D[10];

        private void OnJumpBuffer()
        {
            if (inputTimer > 0 && coyoteTimer > 0)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpHeight
                );

                inputTimer = 0;
                coyoteTimer = 0;
            }
        }
    }
}