using UnityEngine.EventSystems;
using CombatSystem.Runtime.Core;

namespace Runtime.Player.Powerups
{
    public interface IProjectileHitModifier
    {
        void OnProjectileHit(Health targetHealth);
    }
}