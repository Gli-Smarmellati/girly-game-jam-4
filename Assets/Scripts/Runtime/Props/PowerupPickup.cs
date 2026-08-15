using System;
using Runtime.Core;
using Runtime.Player;
using Runtime.Player.Powerups;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Props
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Props/Powerup Pickup")]
    public class PowerupPickup : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_InteractionIndicator;

        [Header("Settings")]
        [SerializeField] private PowerupType m_Powerup;

        public UnityEvent onPickup;

        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Behaviour Callbacks
        private void OnDisable() => OnVanish?.Invoke(this);
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            if (!context.Powerups)
            {
                Debug.LogWarning("Couldn't pick up powerup\nPlayer Context is missing a PowerupController\n", this);
                return;
            }

            context.Powerups.Apply(m_Powerup);
            //gameObject.SetActive(false);
            // TODO: when visuals change to pedestal and book, set book sprite to false, then true again when powerup is lost
            onPickup.Invoke();
        }

        public void Focus() => m_InteractionIndicator.SetActive(true);

        public void Unfocus() => m_InteractionIndicator.SetActive(false);
        #endregion
    }
}