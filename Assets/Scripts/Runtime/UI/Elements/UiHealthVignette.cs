using CombatSystem.Runtime.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Health Vignette (UI)")]
    public class UiHealthVignette : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private Color m_Color = Color.red;
        [SerializeField, Range(0f, 1f)] private float m_MaxIntensity = 0.55f;
        [SerializeField] private AnimationCurve m_Ramp = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        #endregion

        #region Private Variables
        private Health _health;
        private Vignette _vignette;
        #endregion

        #region Behaviour Callbacks
        private void OnDestroy()
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
        }
        #endregion

        #region Public Methods
        public void Bind(Health health)
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;

            _health = health;
            _health.OnHealthChanged += OnHealthChanged;

            OnHealthChanged(_health, Health.ChangeType.Heal, _health.GetRatio());
        }
        #endregion

        #region Private Methods
        private bool TryResolveVignette()
        {
            if (_vignette)
                return true;

            var volume = FindFirstObjectByType<Volume>();

            if (!volume || !volume.profile.TryGet(out _vignette))
                return false;

            _vignette.color.overrideState = true;
            _vignette.intensity.overrideState = true;
            _vignette.color.value = m_Color;

            return true;
        }
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (!TryResolveVignette())
                return;

            _vignette.intensity.value = m_MaxIntensity * m_Ramp.Evaluate(1f - ratio);
        }
        #endregion
    }
}