using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Melee;
using Components;
using Runtime.AI;
using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Cry (Powerup)")]
    public class CryPowerup : PowerupBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private HitBox2D m_HitBox;

        [Header("Settings")]
        [SerializeField] private float m_StunDuration = 1.5f;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (m_HitBox)
                return;

            var player = GetComponentInParent<PlayerContext>();

            if (!player)
                return;

            var receiver = player.GetComponentInChildren<MeleeAnimatorEventReceiver2D>(true);

            if (receiver)
                m_HitBox = receiver.HitBox;
        }

        private void OnEnable()
        {
            if (m_HitBox)
                m_HitBox.OnDidHit += OnDidHit;
        }

        private void OnDisable()
        {
            if (m_HitBox)
                m_HitBox.OnDidHit -= OnDidHit;
        }
        #endregion

        #region Public Methods
        public void ApplyStun(Health targetHealth)
        {
            if (!targetHealth.IsAlive())
                return;

            var target = targetHealth.gameObject;

            if (!target.GetComponent<MachineExecutor>())
                return;

            if (!target.TryGetComponent(out EnemyStun stun))
                stun = target.AddComponent<EnemyStun>();

            stun.Stun(m_StunDuration);
        }
        #endregion

        #region Event Methods
        private void OnDidHit(Health targetHealth, AttackData2DSO attackData) => ApplyStun(targetHealth);
        #endregion
    }
}