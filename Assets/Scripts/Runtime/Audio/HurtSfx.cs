using CombatSystem.Runtime.Core;
using FMODUnity;
using UnityEngine;

namespace Runtime.Audio
{
    [RequireComponent(typeof(Health))]
    public class HurtSfx : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private EventReference m_HurtSound;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (!TryGetComponent(out Health health))
                return;

            health.OnHealthChanged += OnHealthChanged;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health health, Health.ChangeType changeType, float maxHealth)
        {
            if (changeType == Health.ChangeType.Damage)
                RuntimeManager.PlayOneShotAttached(m_HurtSound, gameObject);
        }
        #endregion
    }
}