using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Ranged;
using FMODUnity;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Hit Reaction (Player)")]
    [RequireComponent(typeof(PlayerMovementController))]
    public class PlayerHitReaction : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health health;
        [SerializeField] private PlayerMovementController movement;

        [Header("Settings")]
        [SerializeField] private bool useKnockback = true;
        [SerializeField] private bool useSlowDown = true;

        [Space]
        [SerializeField] private float knockbackForce = 6f;
        [SerializeField, Range(0f, 1f)] private float upwardBias = 0.4f;

        [Space]
        [SerializeField] private EventReference m_HurtSound;
        #endregion

        #region Private Variables
        private Vector2 _sourcePosition;
        private bool _hasSource;
        private bool _hitPending;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!health)
                health = GetComponentInParent<Health>();

            if (!movement)
                movement = GetComponent<PlayerMovementController>();
        }

        private void OnEnable()
        {
            if (!health)
                return;

            health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (health)
                health.OnHealthChanged -= OnHealthChanged;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out DamageDealer _) && !other.TryGetComponent(out Projectile2D _))
                return;

            _sourcePosition = other.transform.position;
            _hasSource = true;
        }

        private void FixedUpdate()
        {
            if (!_hitPending)
                return;

            _hitPending = false;

            if (useSlowDown)
                movement.SlowDownInput();

            if (useKnockback && _hasSource)
            {
                var direction = new Vector2(Mathf.Sign(transform.position.x - _sourcePosition.x), upwardBias).normalized;
                movement.Knockback(direction * knockbackForce);
            }

            _hasSource = false;
        }
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (changeType != Health.ChangeType.Damage)
                return;

            _hitPending = true;
            RuntimeManager.PlayOneShotAttached(m_HurtSound, gameObject);
        }
        #endregion
    }
}