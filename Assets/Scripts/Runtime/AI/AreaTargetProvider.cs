using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI
{
    [AddComponentMenu("AI/Area Target Provider")]
    [RequireBaseComponent(typeof(Collider2D))]
    public class AreaTargetProvider : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Collider2D m_Collider;

        [Space]
        [SerializeField] private CharacterContextBase m_Context;

        [Header("Settings")]
        [SerializeField, Tag] private string m_TagFilter = "Player";
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Collider)
                m_Collider = GetComponent<Collider2D>();
            else
                m_Collider.isTrigger = true;
        }

        private void Awake() => transform.SetParent(null, true);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out ITarget target))
                return;

            if (!string.IsNullOrWhiteSpace(m_TagFilter) && !other.CompareTag(m_TagFilter))
                return;

            m_Context.SetTarget(target);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.TryGetComponent(out ITarget target))
                return;

            if (!string.IsNullOrWhiteSpace(m_TagFilter) && !other.CompareTag(m_TagFilter))
                return;

            m_Context.SetTarget(target);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.TryGetComponent(out ITarget _))
                return;

            if (!string.IsNullOrWhiteSpace(m_TagFilter) && !other.CompareTag(m_TagFilter))
                return;

            m_Context.ClearTarget();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}