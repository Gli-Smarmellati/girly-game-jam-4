using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Ranged;
using CombatSystem.Runtime.Utility;
using UnityEngine;
using Runtime.Environment.Torch;
using Runtime.VisualEffects;
using Runtime.Core;
using Runtime.Player.Powerups;

namespace Runtime.Props
{
    [AddComponentMenu("Props/Torch")]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(RangedHitReceiver))]
    public class Torch : MonoBehaviour
    {
        #region Public Variables
        #endregion

        #region Private Variables
        private Health _health;
        private TorchContext _context;
        private RangedHitReceiver _receiver;
        #endregion

        #region Behaviour Callbacks
        private void Start()
        {
            _health = GetComponent<Health>();
            _context = GetComponent<TorchContext>();
            _receiver = GetComponent<RangedHitReceiver>();

            var visual = GetComponentInChildren<TorchVisualController>();
            if (visual != null && visual.isStartLitLit)
            {
                CleanUp();
                return;
            }
            _receiver.OnHit += OnHit;
        }

        private void OnDestroy()
        {
            if (_receiver)
                _receiver.OnHit -= OnHit;
        }
        #endregion

        #region Private Methods
        private bool IsFireActive()
        {
            var player = GameManager.Singleton.GetPlayer();
            return player.GetComponentInChildren<FirePowerup>(false);
        }

        private void LightUp()
        {
            _context?.TriggerTorchLighten();
            CleanUp();
        }

        private void CleanUp()
        {
            if (TryGetComponent(out DamageOverTime dot))
                Destroy(dot);

            Destroy(this);
            Destroy(_health);

            if (TryGetComponent(out Collider2D col))
                Destroy(col);
        }
        #endregion

        #region Event Methods
        private void OnHit()
        {
            if (!IsFireActive())
                return;

            LightUp();
        }
        #endregion
    }
}