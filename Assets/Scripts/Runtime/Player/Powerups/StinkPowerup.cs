using CombatSystem.Runtime.Core;
using Runtime.VisualEffects;
using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerups/Stink (Powerup)")]
    public class StinkPowerup : PowerupBase
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private DamageTypeSO m_DamageType;
        [SerializeField] private float m_Damage = 1f;
        [SerializeField] private float m_Radius = 2.5f;
        [SerializeField, Min(0.05f)] private float m_Interval = 0.5f;

        [Space]
        [SerializeField] private ContactFilter2D m_TargetFilter;

        [Space]
        [SerializeField, Min(1)] private int m_VfxCount = 3;
        #endregion

        #region Private Variables
        private readonly Collider2D[] _hits = new Collider2D[16];

        private float _timer;
        #endregion

        #region Behaviour Callbacks
        private void OnEnable() => _timer = m_Interval;

        private void Update()
        {
            _timer -= Time.deltaTime;

            if (_timer > 0f)
                return;

            _timer = m_Interval;
            DamageTargets();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, m_Radius);
            Gizmos.color = Color.white;
        }
        #endregion

        #region Private Methods
        private void DamageTargets()
        {
            var count = Physics2D.OverlapCircle(transform.position, m_Radius, m_TargetFilter, _hits);

            for (var i = 0; i < count; i++)
            {
                if (!_hits[i].TryGetComponent(out Health health))
                    continue;

                health.Damage(m_DamageType, m_Damage);
                if (_hits[i].TryGetComponent(out VfxAcid acid))
                    acid.Burst(m_VfxCount);
            }
        }
        #endregion
    }
}