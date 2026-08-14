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
        #region Overrides
        protected override void OnEvaluateHit(GameObject target)
        {
            base.OnEvaluateHit(target);

            if (!Shooter || !target.TryGetComponent(out Health health))
                return;

            var player = Shooter.GetComponentInParent<PlayerContext>();

            if (!player)
                return;

            var modifiers = player.GetComponentsInChildren<IProjectileHitModifier>(false);

            foreach (var modifier in modifiers)
            {
                modifier.OnProjectileHit(health);
            }
        }
        #endregion
    }
}