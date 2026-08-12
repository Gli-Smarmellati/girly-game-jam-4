using CombatSystem.Runtime.Core;
using Runtime.Core;
using System.Collections;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Freeze Frame (Vfx)")]
    public class VfxFreezeFrame : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_Duration = 0.08f;
        [SerializeField, Range(0f, 1f)] private float m_FrozenTimeScale = 0f;
        #endregion

        #region Private Variables
        private Health _health;
        private Coroutine _freezeCoroutine;
        #endregion

        #region Behaviour Callbacks
        private void Start()
        {
            var player = GameManager.Singleton.GetPlayer();

            if (!player)
                return;

            _health = player.Health;
            _health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (_freezeCoroutine == null)
                return;

            _freezeCoroutine = null;
            RestoreTimeScale();
        }

        private void OnDestroy()
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
        }
        #endregion

        #region Public Methods
        [ContextMenu("Test Freeze")]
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
