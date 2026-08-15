using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Acid Particles (Vfx)")]
    public class VfxAcid : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private ParticleSystem m_Particles;
        #endregion

        #region Public Methods
        public void Burst(int count) => m_Particles.Emit(count);
        #endregion
    }
}