using CombatSystem.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using System.Collections;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Sprite Hit Flash (Vfx)")]
    public class VfxSpriteHitFlash : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health m_Health;
        [SerializeField] private Transform m_SpriteRoot;

        [Header("Settings")]
        [SerializeField, ColorUsage(true, true)] private Color m_FlashColor = new(4f, 4f, 4f, 1f);
        [SerializeField] private float m_Duration = 0.25f;
        [SerializeField] private AnimationCurve m_Curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        #endregion

        #region Private Variables
        private SpriteRenderer[] _renderers;
        private Color[] _originalColors;
        private Coroutine _flashCoroutine;
        private Color _tint = Color.white;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Health)
                m_Health = GetComponentInParent<Health>();

            if (!m_SpriteRoot)
                m_SpriteRoot = transform;
        }

        private void Awake()
        {
            if (!m_SpriteRoot)
                m_SpriteRoot = transform;

            _renderers = m_SpriteRoot.GetComponentsInChildren<SpriteRenderer>(true);
            _originalColors = new Color[_renderers.Length];

            for (var i = 0; i < _renderers.Length; i++)
                _originalColors[i] = _renderers[i].color;
        }

        private void OnEnable()
        {
            if (!m_Health)
                return;

            m_Health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (m_Health)
                m_Health.OnHealthChanged -= OnHealthChanged;

            if (_flashCoroutine == null)
                return;

            _flashCoroutine = null;
            RestoreColors();
        }
        #endregion

        #region Public Methods
        [Button("Test Flash")]
        public void Flash()
        {
            if (_renderers == null || _renderers.Length == 0)
                return;

            if (_flashCoroutine != null)
                StopCoroutine(_flashCoroutine);

            _flashCoroutine = StartCoroutine(FlashCoroutine());
        }

        public void SetTint(Color tint)
        {
            _tint = tint;
            RestoreColors();
        }
        #endregion

        #region Private Methods
        private IEnumerator FlashCoroutine()
        {
            var elapsed = 0f;

            while (elapsed < m_Duration)
            {
                elapsed += Time.unscaledDeltaTime;
                ApplyColors(m_Curve.Evaluate(Mathf.Clamp01(elapsed / m_Duration)));
                yield return null;
            }

            _flashCoroutine = null;
            RestoreColors();
        }

        private void ApplyColors(float strength)
        {
            for (var i = 0; i < _renderers.Length; i++)
            {
                if (!_renderers[i])
                    continue;

                _renderers[i].color = Color.Lerp(_originalColors[i] * _tint, m_FlashColor, strength);
            }
        }

        private void RestoreColors() => ApplyColors(0f);
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (changeType != Health.ChangeType.Damage)
                return;

            Flash();
        }
        #endregion
    }
}
