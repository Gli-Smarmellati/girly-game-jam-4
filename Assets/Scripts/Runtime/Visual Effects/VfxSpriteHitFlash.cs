using CombatSystem.Runtime.Core;
using Runtime.Core;
using System.Collections;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Sprite Hit Flash (Vfx)")]
    public class VfxSpriteHitFlash : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField, ColorUsage(true, true)] private Color m_FlashColor = new(4f, 4f, 4f, 1f);
        [SerializeField] private float m_Duration = 0.25f;
        [SerializeField] private AnimationCurve m_Curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        #endregion

        #region Private Variables
        private Health _health;
        private SpriteRenderer[] _renderers;
        private Color[] _originalColors;
        private Coroutine _flashCoroutine;
        #endregion

        #region Behaviour Callbacks
        private void Start()
        {
            var player = GameManager.Singleton.GetPlayer();

            if (!player)
                return;

            _renderers = player.GetComponentsInChildren<SpriteRenderer>(true);
            _originalColors = new Color[_renderers.Length];

            for (var i = 0; i < _renderers.Length; i++)
                _originalColors[i] = _renderers[i].color;

            _health = player.Health;
            _health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (_flashCoroutine == null)
                return;

            _flashCoroutine = null;
            RestoreColors();
        }

        private void OnDestroy()
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
        }
        #endregion

        #region Public Methods
        [ContextMenu("Test Flash")]
        public void Flash()
        {
            if (_renderers == null || _renderers.Length == 0)
                return;

            if (_flashCoroutine != null)
                StopCoroutine(_flashCoroutine);

            _flashCoroutine = StartCoroutine(FlashCoroutine());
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

                _renderers[i].color = Color.Lerp(_originalColors[i], m_FlashColor, strength);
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
