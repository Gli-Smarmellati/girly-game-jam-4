using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Ranged;
using Runtime.Player;
using Runtime.Player.Powerups;
using UnityEngine;

namespace Runtime.Props
{
    [AddComponentMenu("Props/Player Projectile")]
    public class PlayerProjectile : Projectile2D
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_FireVisual;
        #endregion

        #region Private Variables
        private FirePowerup _fire;
        private CryPowerup _cry;
        #endregion

        #region Overrides
        protected override void OnShoot(Vector2 direction, float speed)
        {
            base.OnShoot(direction, speed);

            if (!Shooter)
                return;

            var player = Shooter.GetComponentInParent<PlayerContext>();

            if (!player)
                return;

            _fire = player.GetComponentInChildren<FirePowerup>(false);
            _cry = player.GetComponentInChildren<CryPowerup>(false);

            m_FireVisual?.SetActive(_fire?.isActiveAndEnabled ?? false);
        }

        // Shouldn't destroy when hitting a torch
        protected override bool OnCanDestroyOnTrigger(Collider2D other) {
            if (!other.TryGetComponent(out RangedHitReceiver _))
                return false;

            return !other.transform.TryGetComponent(out Torch _);
        }

        protected override void OnEvaluateHit(GameObject target)
        {
            base.OnEvaluateHit(target);

            if (!target.TryGetComponent(out Health health))
                return;

            if (_fire)
                _fire.ApplyBonus(health);

            if (_cry)
                _cry.ApplyStun(health);
        }
        #endregion
    }
}