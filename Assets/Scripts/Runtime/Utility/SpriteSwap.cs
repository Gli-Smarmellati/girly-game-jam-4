using UnityEngine;

namespace Runtime.Utility {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteSwap : MonoBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;

        [Header("Settings")]
        [SerializeField] private Sprite m_Default;
        [SerializeField] private Sprite m_Swap;
        #endregion

        #region Public Methods
        public void Set(bool swap) => m_SpriteRenderer.sprite = swap ? m_Swap : m_Default;
        #endregion
    }
}