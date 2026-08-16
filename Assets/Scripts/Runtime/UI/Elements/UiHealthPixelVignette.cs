using CombatSystem.Runtime.Core;
using Izinspector.Runtime.Types;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Health Pixel Vignette (UI)")]
    public class UiHealthPixelVignette : MonoBehaviour
    {
        private static readonly int ShaderProp_Pixels = Shader.PropertyToID("_Pixels");

        #region Public Variables
        [Header("References")]
        [SerializeField] private Image m_VignetteImage;

        [Header("Settings")]
        [SerializeField] private Range m_PixelsRange = new(0, 256);
        #endregion

        #region Private Variables
        private Health _health;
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

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            m_VignetteImage.materialForRendering.SetFloat(ShaderProp_Pixels, m_PixelsRange.GetInterpolated(ratio));
        }
        #endregion
    }
}