using CombatSystem.Runtime.Core;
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
    public class Torch : MonoBehaviour
    {
        #region Public Variables
        #endregion

        #region Private Variables
        private Health _health;
        private TorchContext _context;
        #endregion

        #region Behaviour Callbacks
        private void Start()
        {
            _health = GetComponent<Health>();
            _context = GetComponent<TorchContext>();

            var visual = GetComponentInChildren<TorchVisualController>();
            if (visual != null && visual.isStartLitLit)
            {
                CleanUp();
                return;
            }
            _health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnHealthChanged -= OnHealthChanged;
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
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (changeType != Health.ChangeType.Damage || !IsFireActive())
                return;

            LightUp();
        }
        #endregion
    }
}