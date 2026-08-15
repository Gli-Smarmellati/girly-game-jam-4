using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Shared Visual (Vfx)")]
    public class VfxSharedVisual : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Visual;
        #endregion

        #region Private Variables
        private int _users;
        #endregion

        #region Public Methods
        public void Acquire()
        {
            _users++;
            m_Visual.SetActive(true);
        }

        public void Release()
        {
            _users--;
            m_Visual.SetActive(_users > 0);
        }
        #endregion
    }
}