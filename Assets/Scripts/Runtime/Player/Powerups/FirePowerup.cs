using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Melee;
using CombatSystem.Runtime.Utility;
using Runtime.Props;
using Runtime.VisualEffects;
using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Fire (Powerup)")]
    public class FirePowerup : PowerupBase, IProjectileHitModifier
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private HitBox2D m_HitBox;

        [Header("Settings")]
        [SerializeField] private DamageTypeSO m_DamageType;
        [SerializeField] private float m_DamagePerTick = 1f;
        [SerializeField, Min(0.05f)] private float m_TickInterval = 0.5f;
        [SerializeField, Min(0.1f)] private float m_BurnDuration = 3f;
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
        public void ApplyBonus(Health targetHealth)
        {
            if (!targetHealth.IsAlive())
                return;

            if (targetHealth.TryGetComponent(out Torch _))
            {
                targetHealth.Damage(m_DamageType, targetHealth.MaxHealth);
                return;
            }

            if (targetHealth.TryGetComponent(out DamageOverTime existing))
                Destroy(existing);

            var dot = targetHealth.gameObject.AddComponent<DamageOverTime>();
            dot.hideFlags = HideFlags.NotEditable;
            dot.Set(m_DamageType, m_DamagePerTick, m_TickInterval);

            Destroy(dot, m_BurnDuration);

            if (targetHealth.TryGetComponent(out VfxBurning burning))
                burning.Show(dot);
        }
        #endregion

        #region Event Methods
        private void OnDidHit(Health targetHealth, AttackData2DSO attackData) => ApplyBonus(targetHealth);

        public void OnProjectileHit(Health targetHealth)
        {
            ApplyBonus(targetHealth);
        }
        #endregion
    }
}