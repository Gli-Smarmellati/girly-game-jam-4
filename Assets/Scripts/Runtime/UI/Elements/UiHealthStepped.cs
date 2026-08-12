using System.Collections.Generic;
using CombatSystem.Runtime.Core;
using Runtime.UI.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Health Stepped (UI)")]
    public class UiHealthStepped : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_HealthIndicator;

        [Header("Settings")]
        [SerializeField] private List<Sprite> m_HealthSteps = new();
        #endregion

        #region Private Variables
        private Health _health;

        private IUiFeedback _feedback;
        #endregion

        #region Public Methods
        protected override void Awake() => _feedback = GetComponent<IUiFeedback>();

        public void Bind(Health health)
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
            _health = health;

            _health.OnHealthChanged += OnHealthChanged;
            OnHealthChanged(_health, Health.ChangeType.Heal, _health.Current);
        }
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health health, Health.ChangeType changeType, float healthRate)
        {
            var healthStep = Mathf.CeilToInt(health.Current);
            healthStep = Mathf.Clamp(healthStep, 0, m_HealthSteps.Count - 1);
            m_HealthIndicator.overrideSprite = m_HealthSteps[^healthStep];

            _feedback.PlayFeedback();

            Debug.Log($"Health step: {healthStep}\n", this);
        }
        #endregion
    }
}