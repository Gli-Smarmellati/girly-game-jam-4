using CombatSystem.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Runtime.Core;
using System.Collections;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Freeze Frame (Vfx)")]
    public class VfxFreezeFrame : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health m_Health;

        [Header("Settings")]
        [SerializeField] private float m_Duration = 0.08f;
        [SerializeField, Range(0f, 1f)] private float m_FrozenTimeScale = 0f;
        #endregion

        #region Private Variables
        private Coroutine _freezeCoroutine;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Health)
                m_Health = GetComponentInParent<Health>();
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

            if (_freezeCoroutine == null)
                return;

            _freezeCoroutine = null;
            RestoreTimeScale();
        }
        #endregion

        #region Public Methods
        [Button("Test Freeze")]
        public void Freeze()
        {
            if (GameManager.Singleton.State != GameState.Playing)
                return;

            if (_freezeCoroutine != null)
                StopCoroutine(_freezeCoroutine);

            _freezeCoroutine = StartCoroutine(FreezeCoroutine());
        }
        #endregion

        #region Private Methods
        private IEnumerator FreezeCoroutine()
        {
            Time.timeScale = m_FrozenTimeScale;

            yield return new WaitForSecondsRealtime(m_Duration);

            _freezeCoroutine = null;
            RestoreTimeScale();
        }

        private void RestoreTimeScale()
        {
            if (GameManager.Singleton.State == GameState.Paused)
                return;

            Time.timeScale = 1f;
        }
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (changeType != Health.ChangeType.Damage)
                return;

            Freeze();
        }
        #endregion
    }
}
