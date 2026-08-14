using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Glide (Powerup)")]
    public class GlidePowerup : PowerupBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerMovementController m_Movement;

        [Header("Settings")]
        [SerializeField] private float m_FallSpeed = 1.5f;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Movement)
                m_Movement = GetComponentInParent<PlayerMovementController>();
        }

        private void OnEnable() => m_Movement.SetGlideFallSpeed(m_FallSpeed);

        private void OnDisable() => m_Movement.SetGlideFallSpeed(0f);
        #endregion
    }
}