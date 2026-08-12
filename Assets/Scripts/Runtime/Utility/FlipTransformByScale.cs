using UnityEngine;

namespace Runtime.Utility
{
    public class FlipTransformByScale : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private Transform m_Target;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Update() => transform.localRotation = Quaternion.Euler(0, m_Target.localScale.x > 0 ? 0 : 180, 0);
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}