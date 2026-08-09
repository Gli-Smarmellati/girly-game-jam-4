using SmartUI.Runtime.UI.Utility;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Movement Controller (Player)")]
    public class PlayerMovementController : MonoBehaviour
    {
        #region Pubic Variables
        [Header("References")]
        [SerializeField] private InputActionAsset inputActions;

        [Header("Movement Settings")]
        [SerializeField] private float speed = 3.5f;
        [SerializeField] private float jumpHeight = 2f;

        [Space]
        [SerializeField] private float coyoteTime = 0.2f;
        [SerializeField] private float inputBuffer = 0.2f;
        [SerializeField] private float jumpCanceler = 0.5f;

        [Space]
        [SerializeField] private float climbingSpeed = 2f;

        [Header("Ground Settings")]
        [SerializeField] private float groundAngleThreshold = 45f;
        [SerializeField] private float groundCheckDistance = 0.1f;
        [SerializeField] private ContactFilter2D groundCastFilter;
        #endregion

        #region Private Variables
        private Vector2 _velocity;

        private InputAction _moveAction;
        private InputAction _jumpAction;

        private Rigidbody2D _rb;
        private Collider2D _col;
        private SpriteRenderer _sprite;

        private RaycastHit2D[] _results = new RaycastHit2D[10];

        private bool _onGround = true;
        private bool _onLadder;

        private Vector2Bool _isInput;

        private float _coyoteTimer;
        private float _inputTimer;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<Collider2D>();
            _sprite = GetComponentInChildren<SpriteRenderer>();

            _moveAction = inputActions.FindAction("Player/Move");
            _jumpAction = inputActions.FindAction("Player/Jump");

            _moveAction.performed += OnMove;
            _moveAction.canceled += OnMove;

            _jumpAction.performed += OnJump;
            _jumpAction.canceled += OnJumpCanceled;
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _jumpAction.Enable();
        }

        private void FixedUpdate()
        {
            _onGround = RaycastGround();

            _rb.linearVelocity = new Vector2(
                _velocity.x * speed,
                _onLadder && _isInput.y ? _velocity.y * climbingSpeed : _rb.linearVelocity.y
            );

            if (_velocity.x > 0)
                _sprite.flipX = false;
            else if (_velocity.x < 0)
                _sprite.flipX = true;

            if (_onGround)
                _coyoteTimer = coyoteTime;
            else
                _coyoteTimer -= Time.fixedDeltaTime;

            _inputTimer -= Time.fixedDeltaTime;

            OnJumpBuffer();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Ladder"))
                _onLadder = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Ladder"))
                _onLadder = false;
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _jumpAction.Disable();
        }
        #endregion

        #region Private Methods
        private bool RaycastGround()
        {
            var bounds = _col.bounds;
            var hitCount = Physics2D.BoxCast(
                bounds.center,
                bounds.size,
                0f,
                Vector2.down,
                groundCastFilter,
                _results,
                groundCheckDistance
            );

            for (var i = 0; i < hitCount; i++)
            {
                var hit = _results[i];
                if (hit.collider == _col) continue;

                var angle = Vector2.Angle(hit.normal, Vector2.up);
                if (angle <= groundAngleThreshold)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnJumpBuffer()
        {
            if (_inputTimer > 0 && _coyoteTimer > 0)
            {
                _rb.linearVelocity = new Vector2(
                    _rb.linearVelocity.x,
                    jumpHeight
                );

                _inputTimer = 0;
                _coyoteTimer = 0;
            }
        }
        #endregion

        #region Event Methods
        private void OnMove(InputAction.CallbackContext context)
        {
            _velocity = context.ReadValue<Vector2>();
            _isInput.x = !Mathf.Approximately(0, _velocity.x);
            _isInput.y = !Mathf.Approximately(0, _velocity.y);
        }

        private void OnJump(InputAction.CallbackContext context) => _inputTimer = inputBuffer;

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            if(_rb.linearVelocity.y > 0)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * jumpCanceler);
        }
        #endregion
    }
}