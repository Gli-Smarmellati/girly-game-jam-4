using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Camera Boundary Helper")]
    public class CameraBoundaryHelper : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private CinemachineConfiner2D m_Confiner;
        #endregion

        #region Private Variables
        private readonly List<Collider2D> _boundaries = new();
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Confiner ??= GetComponentInChildren<CinemachineConfiner2D>();
        #endregion

        #region Public Methods
        public void RequestBound(Collider2D collider)
        {
            _boundaries.Add(collider);
            UpdateBoundary();
        }

        public void ReleaseBound(Collider2D collider)
        {
            _boundaries.Remove(collider);
            UpdateBoundary();
        }
        #endregion

        #region Private Methods
        private void UpdateBoundary()
        {
            if (_boundaries.Count <= 0)
            {
                Debug.LogWarning("No more boundaries left\nDisabling Confiner\n", this);
                m_Confiner.enabled = false;
                return;
            }

            m_Confiner.BoundingShape2D = _boundaries[^1];
            m_Confiner.InvalidateBoundingShapeCache();
            m_Confiner.enabled = true;
        }
        #endregion
    }
}