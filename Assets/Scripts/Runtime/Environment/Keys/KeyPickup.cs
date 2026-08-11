using System;
using Runtime.Core;
using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Environment/Key Pickup")]
    [RequireComponent(typeof(Collider2D))]
    public class KeyPickup : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Highlight;

        [Header("Settings")]
        [SerializeField] private bool m_ManualPickUp = true;
        [SerializeField] private int m_KeysGiven = 1;
        #endregion

        #region Properties
        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            var col = GetComponent<Collider2D>();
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

        public void Focus() => m_Highlight?.SetActive(true);

        public void Unfocus() => m_Highlight?.SetActive(false);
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
            Destroy(gameObject);
        }
        #endregion
    }
}