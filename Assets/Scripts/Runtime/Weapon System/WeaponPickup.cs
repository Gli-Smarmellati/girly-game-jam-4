using FMODUnity;
using Runtime.Core;
using Runtime.Player;
using Runtime.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Props
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Props/Weapon Pickup")]
    public class WeaponPickup : MonoBehaviour, PlayerInt, IDrop
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_WeaponAnimatedIcon;

        [Space]
        [SerializeField] private GameObject m_InteractionIndicator;

        [Header("Settings")]
        [SerializeField] private WeaponSO m_WeaponData;
        [SerializeField] private EventReference m_PickupEvent;
        [SerializeField] private EventReference m_DropEvent;

        public UnityEvent onPickup;

        public event System.Action<PlayerInt> OnVanish;
        #endregion

        #region Private Variables
        private Rigidbody2D _body;

        private static readonly int AnimProp_Highlight = Animator.StringToHash("Highlight");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _body = GetComponent<Rigidbody2D>();

        private void OnDisable() => OnVanish?.Invoke(this);
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            if (!context.Weapons)
            {
                Debug.LogWarning("Couldn't pick up weapon\nPlayer Context is missing a WeaponController\n", this);
                return;
            }

            context.Weapons.PickupWeapon(this);
            if (!m_PickupEvent.IsNull)
                RuntimeManager.PlayOneShot(m_PickupEvent, transform.position);
            onPickup?.Invoke();
            gameObject.SetActive(false);
        }

        public void Focus()
        {
            m_InteractionIndicator.SetActive(true);
            m_WeaponAnimatedIcon.SetBool(AnimProp_Highlight, true);
        }

        public void Unfocus()
        {
            m_InteractionIndicator.SetActive(false);
            m_WeaponAnimatedIcon.SetBool(AnimProp_Highlight, false);
        }
        #endregion

        #region Public Methods
        public WeaponSO GetData() => m_WeaponData;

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
        #endregion

        #region Event Methods
        #endregion
    }
}