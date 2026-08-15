using System.Collections;
using FMODUnity;
using Runtime.Audio;
using Runtime.Props;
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
        [SerializeField] private float climbingStepDistance = 0.2f;
        [SerializeField] private EventReference climbingSound;

        [Space]
        [SerializeField] private float maxSlowDownTime = 0.25f;

        [Header("Ground Settings")]
        [SerializeField] private float groundAngleThreshold = 45f;
        [SerializeField] private float groundCheckDistance = 0.1f;
        [SerializeField] private ContactFilter2D groundCastFilter;
        [SerializeField] private PlayerAnimation playerAnimation;
        #endregion

        #region Private Variables
        private FootstepsPlayer _footstepsPlayer;

        private Vector2 _velocity;

        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _dropAction;

        private Rigidbody2D _rb;
        private Collider2D _col;
        private SpriteRenderer _sprite;

        private RaycastHit2D[] _results = new RaycastHit2D[10];

        private bool _onGround = true;
        private bool _onLadder;
        private PlatformEffector2D _platform;

        private Vector2Bool _isInput;

        private float _coyoteTimer;
        private float _inputTimer;

        private float _slowDownTimer;
        private float _jumpMultiplier = 1f;
        private float _glideFallSpeed;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _footstepsPlayer = gameObject.AddComponent<FootstepsPlayer>();
            _footstepsPlayer.hideFlags = HideFlags.NotEditable;
            _footstepsPlayer.OverrideEvent(climbingSound);

            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<Collider2D>();

            _moveAction = inputActions.FindAction("Player/Move");
            _jumpAction = inputActions.FindAction("Player/Jump");
            _dropAction = inputActions.FindAction("Player/Drop");

            _moveAction.performed += OnMove;
            _moveAction.canceled += OnMove;

            _jumpAction.performed += OnJump;
            _jumpAction.canceled += OnJumpCanceled;

            _dropAction.performed += OnDrop;
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _jumpAction.Enable();
            _dropAction.Enable();
        }

        private float _lastPosY;
        private void Update()
        {
            if (!_onLadder)
                return;

            var dist = Mathf.Abs(_lastPosY - transform.position.y);
            Debug.Log($"Distance: {dist} ({dist/climbingStepDistance} %)\n");
            if (dist < climbingStepDistance)
                return;

            _lastPosY = transform.position.y;
            _footstepsPlayer.PlayFootstep(null);
            Debug.Log("Playing ladder sound\n", this);
        }

        private void FixedUpdate()
        {
            _onGround = RaycastGround();

            if (_slowDownTimer > 0f)
                _slowDownTimer -= Time.fixedDeltaTime;

            var weight = maxSlowDownTime > 0f ? 1f - Mathf.Clamp01(_slowDownTimer / maxSlowDownTime) : 1f;

            var verticalVelocity = _rb.linearVelocity.y;
            if (_onLadder && (!_jumpAction.IsPressed() || _isInput.y))
                verticalVelocity = _isInput.y ? _velocity.y * climbingSpeed : 0f;

            if (_glideFallSpeed > 0f && !_onGround && !_onLadder && verticalVelocity < 0f && _jumpAction.IsPressed())
                verticalVelocity = Mathf.Max(verticalVelocity, -_glideFallSpeed);

            _rb.linearVelocity = new Vector2(
                Mathf.Lerp(_rb.linearVelocity.x, _velocity.x * speed, weight),
                verticalVelocity
            );

            if (_onGround)
                _coyoteTimer = coyoteTime;
            else
                _coyoteTimer -= Time.fixedDeltaTime;

            _inputTimer -= Time.fixedDeltaTime;

            OnJumpBuffer();

            if (!playerAnimation)
                return;

            playerAnimation.SetMovementState(
                _onGround,
                _velocity.x,
                _rb.linearVelocity.y
            );
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Ladder"))
                return;

            _onLadder = true;
            if (other.TryGetComponent(out Ladder ladder))
            {
                Debug.Log($"Stepped on ladder: {ladder.name}\n", ladder);
                _footstepsPlayer.ChangeGroundType(ladder.GetMaterial());
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Ladder"))
                return;

            _onLadder = false;
            _footstepsPlayer.ResetGroundType();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _jumpAction.Disable();
            _dropAction.Disable();
        }

        private void OnDestroy()
        {
            _moveAction.performed -= OnMove;
            _moveAction.canceled -= OnMove;

            _jumpAction.performed -= OnJump;
            _jumpAction.canceled -= OnJumpCanceled;

            _dropAction.performed -= OnDrop;
        }
        #endregion

        #region Public Methods
        public void Knockback(Vector2 velocity) => _rb.linearVelocity = velocity;

        public void SlowDownInput() => _slowDownTimer = maxSlowDownTime;

        public void SetJumpMultiplier(float multiplier) => _jumpMultiplier = multiplier;

        public void SetGlideFallSpeed(float fallSpeed) => _glideFallSpeed = fallSpeed;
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

                if (hit.point.y > bounds.min.y + 0.1f) continue;

                var angle = Vector2.Angle(hit.normal, Vector2.up);
                if (angle <= groundAngleThreshold)
                {
                    _platform = hit.collider.GetComponent<PlatformEffector2D>();
                    return true;
                }
            }

            _platform = null;
            return false;
        }

        private void OnJumpBuffer()
        {
            if (_inputTimer <= 0 || _coyoteTimer <= 0)
                return;

            _rb.linearVelocity = new Vector2(
                _rb.linearVelocity.x,
                jumpHeight * _jumpMultiplier
            );

            _inputTimer = 0;
            _coyoteTimer = 0;
        }

        private IEnumerator DropThroughPlatformCO(PlatformEffector2D platform)
        {
            if (!platform.TryGetComponent(out Collider2D platCollider))
                yield break;

            Physics2D.IgnoreCollision(_col, platCollider);
            _rb.AddForce(Vector2.down * 2f, ForceMode2D.Impulse);

            yield return new WaitForSeconds(0.2f);

            Physics2D.IgnoreCollision(_col, platCollider, false);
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
            if (_rb.linearVelocity.y > 0)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * jumpCanceler);
        }

        private void OnDrop(InputAction.CallbackContext context)
        {
            if (!_platform)
                return;

            StartCoroutine(DropThroughPlatformCO(_platform));
        }
        #endregion
    }
}