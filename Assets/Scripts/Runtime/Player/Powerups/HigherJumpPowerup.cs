using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Higher Jump (Powerup)")]
    public class HigherJumpPowerup : PowerupBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerMovementController m_Movement;

        [Header("Settings")]
        [SerializeField] private float m_JumpMultiplier = 1.2f;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Movement)
                m_Movement = GetComponentInParent<PlayerMovementController>();
        }

        private void OnEnable()
        {
            if (!m_Movement)
                return;

            m_Movement.SetJumpMultiplier(m_JumpMultiplier);
        }

        private void OnDisable()
        {
            if (!m_Movement)
                return;

            m_Movement.SetJumpMultiplier(1f);
        }
        #endregion
    }
}