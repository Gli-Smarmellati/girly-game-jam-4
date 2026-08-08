using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime
{
    public class PlayerMovementScript : MonoBehaviour
    {
        [SerializeField] private float speed = 3.5f;
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private InputActionAsset inputActions;

        private Vector2 velocity;
        private InputAction moveAction;
        private InputAction jumpAction;
        private Rigidbody2D rb;
        private SpriteRenderer sprite;

        private bool onGround = true;
 

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sprite = GetComponent<SpriteRenderer>();

            velocity = new Vector2(0, 0);
            
            moveAction = inputActions.FindAction("Player/Move");
            moveAction.performed += OnMove;
            moveAction.canceled += OnMove;

            jumpAction = inputActions.FindAction("Player/Jump");
            jumpAction.performed += OnJump;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            velocity = context.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (onGround)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpHeight
                );

                onGround = false;
            }
        }

        private void FixedUpdate()
        {
            if (velocity.x > 0) { sprite.flipX = false; } else { sprite.flipX = true; }
            rb.linearVelocity = new Vector2(velocity.x * speed, rb.linearVelocity.y );
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // TODO - Check collision normal to make sure it's not a wall
            if (collision.gameObject.CompareTag("Ground"))
            {
                onGround = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            // TODO - Check collision normal to make sure it's not a wall
            if (collision.gameObject.CompareTag("Ground"))
            {
                onGround = false;
            }
        }

    }
}