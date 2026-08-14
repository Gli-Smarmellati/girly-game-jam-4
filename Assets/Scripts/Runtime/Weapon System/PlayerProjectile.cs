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

            var fire = player.GetComponentInChildren<FirePowerup>(false);

            if (fire)
                fire.ApplyBonus(health);

            var cry = player.GetComponentInChildren<CryPowerup>(false);

            if (cry)
                cry.ApplyStun(health);
        }
        #endregion
    }
}