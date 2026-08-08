using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime
{
    public class PlayerMovementScript : MonoBehaviour
    {
        [SerializeField] private float speed = 3.5f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private InputActionAsset inputActions;

        [SerializeField] private float coyoteTime = 0.2f;
        [SerializeField] private float inputBuffer = 0.2f;
        [SerializeField] private float jumpCanceler = 0.5f;

        private Vector2 velocity;

        private InputAction moveAction;
        private InputAction jumpAction;

        private Rigidbody2D rb;
        private SpriteRenderer sprite;

        private bool onGround = true;

        private float coyoteTimer;
        private float inputTimer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sprite = GetComponent<SpriteRenderer>();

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

            onGround = false;
            OnJumpBuffer();
        }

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

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Ground")) return;

            ContactPoint2D[] contacts = new ContactPoint2D[10];
            int contactCount = collision.GetContacts(contacts);

            for (int i = 0; i < contactCount; i++)
            {
                if (contacts[i].normal.y > 0.5f)
                {
                    onGround = true;
                    return;
                }
            }
        }
    }
}