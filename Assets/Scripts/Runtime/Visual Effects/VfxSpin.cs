using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Spin (Vfx)")]
    public class VfxSpin : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_DegreesPerSecond = 45f;
        #endregion

        #region Behaviour Callbacks
        private void Update() => transform.Rotate(0f, 0f, m_DegreesPerSecond * Time.deltaTime);
        #endregion
    }

}