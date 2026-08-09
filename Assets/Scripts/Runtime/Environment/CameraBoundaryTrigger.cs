using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Camera Boundary Trigger")]
    [RequireBaseComponent(typeof(Collider2D))]
    public class CameraBoundaryTrigger : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private Collider2D m_Collider;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Collider ??= GetComponent<Collider2D>();
            m_Collider.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other) {
            if (!other.CompareTag("Player"))
                return;

            if (!other.TryGetComponent(out CameraBoundaryHelper helper))
                return;

            helper.RequestBound(m_Collider);
        }

        private void OnTriggerExit2D(Collider2D other) {
            if (!other.CompareTag("Player"))
                return;

            if (!other.TryGetComponent(out CameraBoundaryHelper helper))
                return;

            helper.ReleaseBound(m_Collider);
        }
        #endregion
    }
}