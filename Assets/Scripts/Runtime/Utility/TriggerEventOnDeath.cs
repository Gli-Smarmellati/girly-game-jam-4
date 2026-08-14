using CombatSystem.Runtime.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Trigger Event On Death")]
    public class TriggerEventOnDeath : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health m_Health;

        public UnityEvent onDeath;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Health ??= GetComponent<Health>();

        private void OnEnable() => m_Health.OnDeath += OnDeath;

        private void OnDisable() => m_Health.OnDeath -= OnDeath;
        #endregion

        #region Event Methods
        private void OnDeath(Health sender) => onDeath?.Invoke();
        #endregion
    }
}