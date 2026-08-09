using System.Collections.Generic;
using CombatSystem.Runtime.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Health Stepped (UI)")]
    public class UiHealthStepped : UIBehaviour
    {
        #region Types
        #endregion

        #region Public Variables
        [SerializeField] private List<Image> m_HealthSteps = new();
        #endregion

        #region Private Variables
        private Health _health;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        public void Bind(Health health)
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
            _health = health;

            _health.OnHealthChanged += OnHealthChanged;
            OnHealthChanged(_health, Health.ChangeType.Heal, _health.Current);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health health, Health.ChangeType changeType, float healthRate)
        {
            var healthStep = Mathf.CeilToInt(health.Current);
            Debug.Log($"Health step: {healthStep}\n", this);
            for (var i = m_HealthSteps.Count - 1; i >= 0; i--)
            {
                var step = m_HealthSteps[i];
                step.enabled = i < healthStep;
            }
        }
        #endregion
    }
}