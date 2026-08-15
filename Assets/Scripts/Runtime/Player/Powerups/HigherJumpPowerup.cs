using Runtime.VisualEffects;
using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Higher Jump (Powerup)")]
    public class HigherJumpPowerup : PowerupBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerMovementController m_Movement;
        [SerializeField] private VfxSharedVisual m_AirflowVfx;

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
            m_AirflowVfx.Acquire();
        }

        private void OnDisable()
        {
            if (!m_Movement)
                return;

            m_Movement.SetJumpMultiplier(1f);
            m_AirflowVfx.Release();
        }
        #endregion
    }
}