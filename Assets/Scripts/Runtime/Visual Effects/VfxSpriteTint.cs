using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Sprite Tint (Vfx)")]
    public class VfxSpriteTint : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private VfxSpriteHitFlash m_Target;

        [Header("Settings")]
        [SerializeField, ColorUsage(true, true)] private Color m_Tint = Color.white;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Target)
                m_Target = GetComponentInParent<VfxSpriteHitFlash>();
        }

        private void OnEnable() => m_Target.SetTint(m_Tint);

        private void OnDisable() => m_Target.SetTint(Color.white);
        #endregion
    }
}