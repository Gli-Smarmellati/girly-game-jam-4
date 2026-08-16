using FMODUnity;
using Runtime.Core;
using Runtime.Player;
using Runtime.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Environment
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Environment/Key Pickup")]
    [RequireComponent(typeof(CircleCollider2D))]
    public class KeyPickup : MonoBehaviour, PlayerInt, IDrop
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Highlight;
        [SerializeField] private Animator m_WeaponAnimatedIcon;

        [Header("Settings")]
        [SerializeField] private bool m_ManualPickUp = true;
        [SerializeField] private int m_KeysGiven = 1;

        [Space]
        [SerializeField] private EventReference m_PickupEvent;
        [SerializeField] private EventReference m_DropEvent;

        public UnityEvent onPickup;

        public event System.Action<PlayerInt> OnVanish;
        #endregion

        #region Private Variables
        private Rigidbody2D _body;

        private static readonly int AnimProp_Highlight = Animator.StringToHash("Highlight");
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            var col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;

            m_WeaponAnimatedIcon ??= GetComponentInChildren<Animator>();
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();

            var col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;

            Unfocus();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (m_ManualPickUp)
                return;

            if (!other.TryGetComponent<PlayerContext>(out var playerContext))
                return;

            ValidateAndPickupKey(playerContext);
        }

        private void OnDisable() => OnVanish?.Invoke(this);
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            if (!m_ManualPickUp)
                return;

            ValidateAndPickupKey(context);
        }

        public void Focus()
        {
            m_Highlight?.SetActive(true);
            m_WeaponAnimatedIcon.SetBool(AnimProp_Highlight, true);
        }

        public void Unfocus()
        {
            m_Highlight?.SetActive(false);
            m_WeaponAnimatedIcon.SetBool(AnimProp_Highlight, false);
        }
        #endregion

        #region Public Methods
        public void DropAt(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);
            if (!m_DropEvent.IsNull)
                RuntimeManager.PlayOneShot(m_DropEvent, transform.position);

            if (!_body)
                return;

            var dir = Quaternion.Euler(0, 0, Random.value * 35f) * Vector3.up;
            _body.AddForce(dir * 2f, ForceMode2D.Impulse);
        }
        #endregion

        #region Private Methods
        private void ValidateAndPickupKey(PlayerContext context)
        {
            if (!context.Keys)
            {
                Debug.LogWarning("Failed to pickup key\nPlayer does not have a key collection\n", context);
                return;
            }

            context.Keys.AddKey(m_KeysGiven);

            RuntimeManager.PlayOneShot(m_PickupEvent);
            onPickup?.Invoke();

            Destroy(gameObject);
        }
        #endregion
    }
}