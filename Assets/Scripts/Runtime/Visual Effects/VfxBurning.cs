using CombatSystem.Runtime.Utility;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Burning (Vfx)")]
    public class VfxBurning : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_Visual;
        #endregion

        #region Private Variables
        private DamageOverTime _dot;
        #endregion

        #region Public Methods
        public void Show(DamageOverTime dot)
        {
            if (_dot)
                _dot.OnRemoved -= OnDotRemoved;

            _dot = dot;
            _dot.OnRemoved += OnDotRemoved;

            m_Visual.SetActive(true);
        }
        #endregion

        #region Event Methods
        private void OnDotRemoved(DamageOverTime dot)
        {
            dot.OnRemoved -= OnDotRemoved;
            _dot = null;

            if (m_Visual)
                m_Visual.SetActive(false);
        }
        #endregion
    }
}